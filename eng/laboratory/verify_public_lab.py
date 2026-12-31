"""Smoke-test a trusted local public publish directory. Prepared by OpenAI Codex."""

import http.client
import os
from pathlib import Path
import socket
import subprocess
import sys
import time


def verify(folder):
    with socket.socket() as sock:
        sock.bind(("127.0.0.1", 0))
        port = sock.getsockname()[1]

    def check(path, expected=200, method="GET", host="rcds-laboratory.azurewebsites.net"):
        client = http.client.HTTPConnection("127.0.0.1", port, timeout=15)
        try:
            client.request(method, path, headers={"Host": host})
            response = client.getresponse()
            body = response.read()
            if response.status != expected:
                raise RuntimeError(f"{method} {path} expected {expected}, got {response.status}")
            if b'not deployed publicly' in body or b'href="/Laboratory/Rcds013' in body:
                raise RuntimeError(f"Local-only content on {path}")
            return body
        finally:
            client.close()

    process = subprocess.Popen(
        ["dotnet", "RCDS.Web.dll", "--urls", f"http://127.0.0.1:{port}"],
        cwd=folder, env=dict(os.environ, DOTNET_ENVIRONMENT="Production", ASPNETCORE_ENVIRONMENT="Production"))
    try:
        for _ in range(100):
            if process.poll() is not None:
                raise RuntimeError("Public host exited during startup")
            try:
                check("/health/ready")
                break
            except ConnectionRefusedError:
                time.sleep(0.1)
        else:
            raise RuntimeError("Public host did not start")
        if b"Interactive laboratory" not in check("/"):
            raise RuntimeError("Missing Laboratory home page")
        check("/Laboratory")
        check("/css/laboratory.css")
        check("/health/live")
        for number, pages in enumerate(("Feedback Chains", "Gluing Sectors Digits Coalgebras Comparisons",
                                        "Functor Morphisms FixedPoints Pairing", "CausalSet Isomorphism",
                                        "Unfold Norm Linearity Order Observation", "Pair Family", ""), 1):
            root = f"/Laboratory/Rcds{number:03}"
            check(root)
            for page in pages.split():
                check(f"{root}/{page}")
        for path in ("/Account", "/api", "/swagger", "/Laboratory/Rcds013", "/Laboratory/Rcds001/Other"):
            check(path, 404)
        check("/Laboratory", 404, "POST")
        check("/Laboratory?" + "x" * 256, 414)
        check("/Laboratory", 400, host="invalid.example")
        print("Public Laboratory smoke checks passed.")
    finally:
        process.terminate()
        process.wait(timeout=15)


if __name__ == "__main__":
    verify(Path(sys.argv[1]).resolve(strict=True))
