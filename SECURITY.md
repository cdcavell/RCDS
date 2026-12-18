# Security policy

RCDS is a research repository maintained by one person. This policy says how to report a security problem and what to expect. It was added on 2026-12-14 as a maintainer-approved exception to the infrastructure freeze; see the [current priority](RESEARCH_STATUS.md#current-priority).

## Reporting a vulnerability

Please report security problems privately, not in a public issue, pull request or discussion.

Use GitHub's private vulnerability reporting: open the repository's **Security** tab and choose **Report a vulnerability**, or go directly to [new security advisory](https://github.com/cdcavell/RCDS/security/advisories/new). Include what is affected (file, workflow, package or page), how to reproduce it, and the impact you expect.

Reports are handled on a best-effort basis by the single maintainer. There is no guaranteed response time.

## Scope

In scope:

- Code, build files and configuration in this repository, including the inherited ASP.NET Core scaffold in `src/RCDS.Web` and `src/RCDS.Infrastructure` (see [what is inherited and what is RCDS work](docs/software-laboratory.md#what-is-inherited-and-what-is-rcds-work)).
- GitHub Actions workflows under `.github/workflows/`.
- The static [project site](https://cdcavell.github.io/RCDS/) and the builder in `eng/site/`.

Out of scope:

- Vulnerabilities in third-party packages, actions or the upstream NetCoreApplicationTemplate. Report those to their maintainers. Dependency updates and scanner findings in this repository are tracked through Dependabot and code scanning.
- Mathematical or research errors. Report those as ordinary issues; see [CONTRIBUTING.md](CONTRIBUTING.md).

## Supported versions

Only the current `main` branch receives security fixes. Tagged pre-releases (`0.0.0-alpha-N`) are research snapshots and are not patched. The project does not operate a hosted instance of the ASP.NET Core application; the only hosted output is the static project site.
