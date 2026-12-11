# RCDS project site

Static source for the RCDS project site, <https://cdcavell.github.io/RCDS/>.

The [Deploy project site](../.github/workflows/pages.yml) workflow publishes this folder unchanged to GitHub Pages whenever a change under `site/` reaches `main`, or when it is run manually. There is no build step and no external fonts, scripts or trackers.

- Keep links relative (or absolute under `/RCDS/`), because the site is served from the `/RCDS/` path.
- Link to documents on GitHub rather than copying them here, so the repository stays the single source of truth.
- When adding a page, add it to `sitemap.xml`.
