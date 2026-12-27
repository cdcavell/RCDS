"""Serve the published browser laboratory on this computer only (issue #386).

Presentation support, not a deployment: it serves static files from a publish directory over the loopback interface and
calculates nothing. See "Standalone browser client" in docs/software-laboratory.md.
"""

import argparse
import functools
import http.server
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
CLIENT_PATH = "RCDS/Laboratory/Rcds007/"


class Handler(http.server.SimpleHTTPRequestHandler):
    # Set explicitly: Python otherwise asks the operating system, and some Windows registries give .js a type that browsers
    # refuse for modules.
    extensions_map = {
        **http.server.SimpleHTTPRequestHandler.extensions_map,
        ".css": "text/css",
        ".html": "text/html; charset=utf-8",
        ".js": "text/javascript",
        ".wasm": "application/wasm",
    }

    def log_request(self, code="-", size="-") -> None:
        # The default access log prints the full request, including laboratory inputs.
        self.log_message("%s %s %s", self.command, getattr(self, "path", "").partition("?")[0], code)

    def end_headers(self) -> None:
        # A new publish must never be mixed with files the browser kept from an old one.
        self.send_header("Cache-Control", "no-store")
        super().end_headers()


def main() -> None:
    parser = argparse.ArgumentParser(description="Serve the published browser laboratory on http://127.0.0.1.")
    parser.add_argument("--directory", type=Path, default=ROOT / "artifacts" / "RCDS.WebAssembly" / "wwwroot")
    parser.add_argument("--port", type=int, default=5196)
    arguments = parser.parse_args()
    if not (arguments.directory / CLIENT_PATH / "index.html").is_file():
        parser.error(f"{arguments.directory} has no {CLIENT_PATH}index.html; publish src/RCDS.WebAssembly first")

    handler = functools.partial(Handler, directory=str(arguments.directory))
    with http.server.ThreadingHTTPServer(("127.0.0.1", arguments.port), handler) as server:
        print(f"Open http://127.0.0.1:{server.server_port}/{CLIENT_PATH} (Ctrl+C stops the preview)", flush=True)
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass


if __name__ == "__main__":
    main()
