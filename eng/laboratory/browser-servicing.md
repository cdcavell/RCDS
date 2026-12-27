# RCDS-007 browser servicing review

[Issue #404](https://github.com/cdcavell/RCDS/issues/404), 2026-12-27. Baseline [4150074](https://github.com/cdcavell/RCDS/commit/4150074340a879041a16ba41faad88e33bf555d7). This maintenance change services the local client. It does not approve a trial or establish public delivery, performance or permanent security.

## Why service the client

Microsoft's [.NET 10 release metadata](https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/10.0/releases.json) listed 10.0.405 and 10.0.16 as the latest SDK and runtime. The [support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) lists .NET 10 LTS as active through 2028-11-14 and requires the latest patch. That end date applies to the release line. Recheck the patch and advisory feeds before any exposure and after a servicing release.

The [December 8, 2026 release notes, Notable Changes](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.16/10.0.16.md#notable-changes) cover these boundaries:

| Surface | Applicability and action |
| --- | --- |
| Browser runtime | The shipped files include System.Text.Json. CVE-2026-128145 and CVE-2026-136570 concern validation and property caching. Component presence warrants servicing. No conclusion about triggering either issue through the bounded calculator inputs follows from that presence. |
| Restore and build | CVE-2026-136567 concerns NuGet source mapping. The repository uses a single mapped source. Use the serviced SDK even though NuGet is absent from the static payload. |
| Server and development machine | The MVC, Kestrel, IIS, Identity, authentication, SignalR and Blazor Server advisories concern different components from the standalone client. In particular, CVE-2026-133297 concerns server circuits. Run MVC on a serviced ASP.NET Core runtime too. The Windows sockets, WinHTTP, QUIC and Linux TLS fixes concern native host paths. The calculator offers no ZIP or COSE input. These scope distinctions do not exempt the runtime from servicing. |

## Resolution and audit

Windows x64, Release, no optional wasm-tools workload. `global.json` now selects 10.0.405 with latestPatch in the feature band. Verify the resolved SDK and installed runtimes on every build machine. The [client project](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/src/RCDS.WebAssembly/RCDS.WebAssembly.csproj) explicitly pins RuntimeFrameworkVersion and the three build pack settings through BrowserPackVersion. The [client lock](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/src/RCDS.WebAssembly/packages.lock.json) is the exact per-ID and content-hash inventory. Only its three SDK-supplied direct entries changed. The other ten project locks are unchanged.

- **Six direct packages.** Microsoft.AspNetCore.App.Internal.Assets, Microsoft.NET.ILLink.Tasks and Microsoft.NET.Sdk.WebAssembly.Pack moved to 10.0.16. Microsoft.AspNetCore.Components.WebAssembly and its DevServer were already at 10.0.16. Microsoft.SourceLink.GitHub remains a private build tool at 10.0.404.
- **29 transitive packages**, including two centrally managed entries. 26 resolve to 10.0.16. Microsoft.Build.Tasks.Git and Microsoft.SourceLink.Common resolve to 10.0.404 and System.IO.Hashing to 10.0.15 through build tooling. None of these three assemblies, SourceLink or DevServer appears in the served files. These package numbers do not determine the native runtime version.
- **Project boundary.** The only project dependencies are Laboratory.Shared and Core. Core has no package references. The boundary tests check the two hosts and compare the runtime setting to the three locked build packs.
- **Package audit.** [nuget.config](../../nuget.config) clears inherited sources and maps all IDs to nuget.org. The [service index](https://api.nuget.org/v3/index.json) advertised the [vulnerability index](https://api.nuget.org/v3/vulnerabilities/index.json). Both base and update resources returned HTTP 200 and were dated 2026-12-24. The solution audit returned 11 projects and no known vulnerable package. This is bounded by the data available on the audit date. Any feed failure, warning or missing project invalidates a clean result.
- **Native runtime.** The separate Microsoft.NETCore.App.Runtime.Mono.browser-wasm download appears in the restored client's `obj/project.assets.json` under framework download dependencies. Confirm the exact version against the published runtimeconfig and compare `_framework/dotnet.native.wasm` byte for byte with the corresponding pack in the NuGet global-packages folder.

| Release publish | Runtime | SHA-256 of native WASM, matching the pack |
| --- | --- | --- |
| SDK 10.0.404 | 10.0.15 | `5fd1cd34ed0f5a877b82e5288408eb489323e90c582c29be4a58cd61a4fc361a` |
| SDK 10.0.405 | 10.0.16 | `27d20b204f83228937660f3c9339246dccd5fedcd2ccdc807bba00ccd985bc18` |

## Publish boundary

Inspect only a fresh publish. The intended static subtree is `wwwroot/RCDS/Laboratory/Rcds007/`. Both versions contained 47 originals (37 WASM, five JavaScript, three ICU data files, one HTML and one CSS) with gzip and Brotli companions, 141 files total. Retain the locale shards for browser language selection. Do not serve the publish root. Exclude its `web.config`, root `dotnet.js`, runtimeconfig and static web asset endpoint JSON. No server settings, user secrets, development server, loose symbols, source maps or source files were found in the subtree.

Review every file name and scan decoded bytes for private key headers, token and credential patterns, connection strings, email and local path markers. Inspect hits without publishing their values. Here the localhost reference was the MVC fallback, the home path was a virtual runtime directory and PDB references were assembly basenames or loader logic. No private values were identified in this review. This is a bounded inspection, not a guarantee. Stop on unexplained content or a compressed representation differing from its original.

## Recheck from a clean checkout

Use the PR's tested commit and a new output folder. The PR records the immutable revision and run results. Do not regenerate lock files during verification.

```powershell
dotnet --version
dotnet --list-runtimes
dotnet nuget list source
dotnet restore RCDS.slnx --locked-mode --no-http-cache -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low
dotnet list RCDS.slnx package --vulnerable --include-transitive --no-restore --format json
dotnet list src/RCDS.WebAssembly package --include-transitive --no-restore --format json
dotnet build RCDS.slnx -c Release --no-restore -warnaserror
dotnet test --solution RCDS.slnx -c Release --no-build
dotnet publish src/RCDS.WebAssembly -c Release --no-restore -o artifacts/RCDS.WebAssembly
Get-FileHash artifacts/RCDS.WebAssembly/wwwroot/RCDS/Laboratory/Rcds007/_framework/dotnet.native.wasm
```

Retest the [MVC inventory](../../docs/software-laboratory.md#mvc-route-and-file-inventory) and [browser parity](../../docs/software-laboratory.md#automated-parity-with-mvc-issue-388). Record any failed or unavailable check separately. Retire older local publishes. The [trial baseline](pages-trial.md) remains historical.

## Follow-up from #405

The earlier file and string checks missed checkout paths inside compressed embedded debug data. The [offline rehearsal](staging-405.md) supersedes that output assessment for trial purposes. Reject default publishes for staging. Use the symbol-free build and verify the exact candidate again before considering exposure.

Prepared with OpenAI Codex (AI) assistance.
