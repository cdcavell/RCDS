"""Serve the immutable #405 tree with a separate local introduction for #406."""
import argparse
import csv
from pathlib import Path

import delivery
import stage_pages


class Preview(delivery.StaticServer):
    def find(self, path):
        if path == "/trial.html":
            return Path(__file__).with_name("trial.html")
        return super().find(path)


def verify(root):
    with Path(__file__).with_name("staging-405.tsv").open(encoding="utf-8") as stream:
        expected = {row["path"]: row["sha256"] for row in csv.DictReader(stream, delimiter="\t")
                    if row["source"] in ("site", "add")}
    if root.name != "RCDS" or stage_pages.inventory(root) != expected:
        raise ValueError("Expected the verified #405 trial/RCDS directory")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", type=Path)
    parser.add_argument("--port", type=int, default=0)
    parser.add_argument("--fault", action="store_true", help="simulate missing dotnet.js until Enter")
    args = parser.parse_args()
    verify(args.root)
    with Preview(args.root.parent, args.root, args.port) as server:
        if args.fault:
            server.faults = {"_framework/dotnet.js": "missing"}
        print(server.origin + "/trial.html", flush=True)
        if args.fault:
            import threading
            threading.Thread(target=server.serve_forever, daemon=True).start()
            input("Press Enter to restore dotnet.js. ")
            server.faults = {}
            input("Press Enter to stop. ")
            server.shutdown()
        else:
            server.serve_forever()


if __name__ == "__main__":
    main()
