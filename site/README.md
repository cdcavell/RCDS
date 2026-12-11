# RCDS project site

Static files for the RCDS project site, <https://cdcavell.github.io/RCDS/>. This folder is not published on its own: [`eng/site/build_site.py`](../eng/site/build_site.py) copies it into the output and adds pages generated from the repository's documents.

| Source (authoritative) | Published page |
| --- | --- |
| `RESEARCH_STATUS.md` | `research-status.html` |
| `CHANGELOG.md` | `changelog.html` |
| `CONTRIBUTING.md` | `contributing.html` |
| `docs/*.md` | `docs/<name>.html` |
| `literature/bibliography.bib` | `references.html` (the `.bib` file is published alongside) |

The documents stay where they are and are never copied into `site/`. Relative links between published documents become links between pages; links to anything else point at the file on GitHub. `sitemap.xml` is generated.

The [Deploy project site](../.github/workflows/pages.yml) workflow builds and deploys the site when any of these sources change on `main`, and builds it without deploying on pull requests that touch them.

## Build locally

```sh
python3 -m venv .venv
.venv/bin/pip install --require-hashes --no-deps -r eng/site/requirements.txt
.venv/bin/python eng/site/build_site.py --out _site
.venv/bin/python -m unittest discover --start-directory eng/site
python3 -m http.server --directory _site
```

The site is served from `/RCDS/` in production, so keep links relative. `404.html` uses absolute `/RCDS/` paths because it is served at any depth.

The builder replaces its output directory, so it refuses the repository, its parents, the source folders and any non-empty directory it did not create (it marks its own output with `.rcds-site-build`).
