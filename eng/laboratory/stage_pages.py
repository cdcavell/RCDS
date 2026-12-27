"""Local-only artifact rehearsal for #405. Run from the engineering checkout, outside the candidate."""
import argparse
import csv
import hashlib
import http.client
import shutil
from pathlib import Path
from urllib.parse import quote

import delivery

CLIENT = "Laboratory/Rcds007/"
URL = "/RCDS/" + CLIENT
QUERY = "?reading=1&zero=0&compare=5&clock="
TYPES = {".wasm": "application/wasm", ".dat": "application/octet-stream",
         ".js": "text/javascript", ".html": "text/html", ".css": "text/css"}


def require(ok, message):
    if not ok:
        raise ValueError(message)


def inventory(root, *, site=False):
    paths = {}
    seen = set()
    require(root.is_dir() and not root.is_symlink() and not root.is_junction(), str(root))
    for path in root.rglob("*"):
        name = path.relative_to(root).as_posix()
        key = name.casefold()
        require(not path.is_symlink() and not path.is_junction() and key not in seen, name)
        seen.add(key)
        if site:
            require(key.split("/")[0] not in ("laboratory", "rcds"), name)
            if name == ".rcds-site-build" and path.is_file():
                continue
        if not path.is_dir():
            require(path.is_file(), name)
            paths[name] = hashlib.sha256(path.read_bytes()).hexdigest()
    return paths


def assemble(root, inputs):
    expected = {}
    for _, files in inputs:
        require(not expected.keys() & files.keys(), "overlapping inputs")
        expected.update(files)
    root.mkdir(parents=True, exist_ok=False)
    for folder, files in inputs:
        for name in files:
            target = root / name
            target.parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(folder / name, target)
    require(inventory(root) == expected, "artifact differs from inputs")
    digest = hashlib.sha256()
    for name, value in sorted(expected.items()):
        digest.update(f"{value}  {name}\n".encode())
    print(root.parent.name, len(expected), sum((root / n).stat().st_size for n in expected), digest.hexdigest())


def check(server, docs, client, active):
    conn = http.client.HTTPConnection("127.0.0.1", server.server_port, timeout=15)

    def get(path, status, expected, mime=None):
        conn.request("GET", path)
        response = conn.getresponse()
        body = response.read()
        require(response.status == status and hashlib.sha256(body).hexdigest() == expected, path)
        if mime:
            require(response.headers.get_content_type() == mime, path)
        return response

    try:
        for name, digest in docs.items():
            get("/RCDS/" + quote(name), 200, digest)
        require(b'id="laboratory"' in (server.site / "index.html").read_bytes(), "missing anchor")
        get("/RCDS/", 200, docs["index.html"])
        for path in ("/RCDS/absent", "/RCDS/RCDS/" + CLIENT, URL.lower(), URL.replace("Rcds", "rcds"),
                     URL + "_framework/missing.wasm", URL + "_framework/Dotnet.js", URL + "unknown/",
                     "/RCDS/.rcds-site-build", URL + "web.config"):
            get(path, 404, docs["404.html"])
        for name, digest in client.items():
            path = "/RCDS/" + name
            if active:
                suffix = Path(name).suffix
                get(path, 200, digest, None if suffix in (".gz", ".br") else TYPES[suffix])
            else:
                get(path, 404, docs["404.html"])
        for path in (URL, URL + QUERY + "2"):
            if active:
                get(path, 200, client[CLIENT + "index.html"])
            else:
                get(path, 404, docs["404.html"])
        if active:
            redirect = get(URL.rstrip("/") + QUERY + "2", 301, hashlib.sha256(b"").hexdigest())
            require(redirect.getheader("Location") == URL + QUERY + "2", "lost query")
        else:
            get(URL.rstrip("/") + QUERY + "2", 404, docs["404.html"])
    finally:
        conn.close()


def history(server):
    with delivery.sync_playwright() as pw:
        browser = pw.chromium.launch()
        print("Chromium", browser.version)
        page = browser.new_page()
        page.route("**/*", lambda route: route.continue_() if route.request.url.startswith(server.origin + "/")
                   else route.abort())
        page.goto(server.address.rstrip("/") + QUERY + "1")
        delivery.ready(page)
        require(page.evaluate("document.baseURI") == server.address, "wrong base")
        record = page.locator("#repro")
        first = record.input_value()
        page.select_option("#clock", "2")
        page.click("button[type=submit]")
        page.wait_for_url(server.address + QUERY + "2")
        second = record.input_value()
        require(first and second and first != second, "unchanged record")
        for action, clock, expected in ((page.reload, "2", second), (page.go_back, "1", first),
                                        (page.go_forward, "2", second)):
            action()
            page.wait_for_function("value => document.querySelector('#repro')?.value === value", arg=expected)
            require(page.url == server.address + QUERY + clock, "history mismatch")
        browser.close()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path)
    parser.add_argument("--serve", action="store_true", help="leave the verified copy open on loopback")
    args = parser.parse_args()
    work = args.directory.resolve()
    site, publish, newer = work / "site", work / "publish/wwwroot", work / "newer"
    docs = inventory(site, site=True)
    updated = inventory(newer, site=True)
    files = inventory(publish)
    client = {name.removeprefix("RCDS/"): digest for name, digest in files.items()}
    with Path(__file__).with_name("staging-405.tsv").open(encoding="utf-8") as stream:
        rows = list(csv.DictReader(stream, delimiter="\t"))
    allowed = {row["path"] for row in rows if row["source"] == "add"}
    require(set(files) == {"RCDS/" + name for name in allowed} and
            all(name.startswith(CLIENT) for name in allowed), "unexpected publish inventory")
    # A plain string scan misses checkout paths inside compressed portable PDBs.
    for name in files:
        if name.endswith(".wasm"):
            require(b"MPDB" not in (publish / name).read_bytes(), f"embedded debug data in {name}")
    require(docs.keys() == updated.keys() and
            {n for n in docs if docs[n] != updated[n]} == {"contributing.html"} and
            b"Offline withdrawal sentinel 405." in (newer / "contributing.html").read_bytes(), "unexpected edit")
    # Bind this rehearsal to the reviewed bytes, including compressed representations.
    observed = set()
    for source, folder, group in (("site", site, docs), ("add", publish / "RCDS", client),
                                  ("edit", newer, {"contributing.html": updated["contributing.html"]})):
        for name, digest in group.items():
            observed.add((source, digest, str((folder / name).stat().st_size), name))
    require(len(rows) == len(observed) and observed == {tuple(row.values()) for row in rows},
            "candidate differs from staging-405.tsv (review before staging)")
    baseline, trial, withdrawn = (work / name / "RCDS" for name in ("baseline", "trial", "withdrawn"))
    assemble(baseline, [(site, docs)])
    assemble(trial, [(site, docs), (publish / "RCDS", client)])
    assemble(withdrawn, [(newer, updated)])
    with delivery.serve(baseline.parent, baseline) as server:
        check(server, docs, client, False)
        server.site, server.client = trial, trial / CLIENT
        check(server, docs, client, True)
        history(server)
        server.site, server.client = withdrawn, withdrawn / CLIENT
        check(server, updated, client, False)
        print("Baseline, trial and withdrawal passed on one loopback origin.")
    if args.serve:
        with delivery.serve(trial.parent, trial) as server:
            input(f"Local trial copy: {server.address} (Enter to stop) ")


if __name__ == "__main__":
    main()
