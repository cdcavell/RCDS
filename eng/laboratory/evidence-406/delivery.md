# RCDS-007 delivery report: check

- Commit: 54d5e548001077ec8f785682b6b5d44c1cbe4d62 (clean checkout)
- System: Windows-11-10.0.26300-SP0, 12 processors, Python 3.13.17, Playwright 1.66.1
- Duration: 187 s
- chromium 161.0.8219.4, RCDS.Core `0.0.0-alpha-16+54d5e548001077ec8f785682b6b5d44c1cbe4d62`
- firefox 162.0.1, RCDS.Core `0.0.0-alpha-16+54d5e548001077ec8f785682b6b5d44c1cbe4d62`

| Browser | Group | Check | Outcome |
| --- | --- | --- | --- |
| chromium | files | 47 files as plain: status, encoding, type and decoded content | pass |
| chromium | files | 47 files as gzip: status, encoding, type and decoded content | pass |
| chromium | files | 47 files as br: status, encoding, type and decoded content | pass |
| chromium | paths | address without the last slash keeps its query | pass |
| chromium | paths | refresh keeps query and result | pass |
| chromium | paths | site home and Back to the result | pass |
| chromium | paths | another page of the site: 200 | pass |
| chromium | paths | client path in another case: 404 | pass |
| chromium | paths | missing file of the client: 404 | pass |
| chromium | paths | path below the client: 404 | pass |
| chromium | paths | folder above the client: 404 | pass |
| chromium | paths | missing page of the site: 404 | pass |
| chromium | paths | framework file in another case: 404 | pass |
| chromium | privacy | own host only, no client referrer, query only with the page | pass |
| chromium | cache | reload with no-cache sends no file twice | pass |
| chromium | cache | reload with max-age=600 sends no file twice | pass |
| chromium | failure and retry | blocked _framework/blazor.webassembly.js | pass |
| chromium | failure and retry | missing _framework/blazor.webassembly.js | pass |
| chromium | failure and retry | truncated _framework/blazor.webassembly.js | pass |
| chromium | failure and retry | blocked _framework/dotnet.js | pass |
| chromium | failure and retry | missing _framework/dotnet.js | pass |
| chromium | failure and retry | truncated _framework/dotnet.js | pass |
| chromium | failure and retry | blocked _framework/dotnet.native.js | pass |
| chromium | failure and retry | missing _framework/dotnet.native.js | pass |
| chromium | failure and retry | truncated _framework/dotnet.native.js | pass |
| chromium | failure and retry | blocked _framework/dotnet.runtime.js | pass |
| chromium | failure and retry | missing _framework/dotnet.runtime.js | pass |
| chromium | failure and retry | truncated _framework/dotnet.runtime.js | pass |
| chromium | failure and retry | blocked _framework/dotnet.native.wasm | pass |
| chromium | failure and retry | missing _framework/dotnet.native.wasm | pass |
| chromium | failure and retry | truncated _framework/dotnet.native.wasm | pass |
| chromium | failure and retry | blocked _framework/RCDS.Core.wasm | pass |
| chromium | failure and retry | missing _framework/RCDS.Core.wasm | pass |
| chromium | failure and retry | truncated _framework/RCDS.Core.wasm | pass |
| chromium | failure and retry | blocked _framework/icudt_EFIGS.dat | pass |
| chromium | failure and retry | missing _framework/icudt_EFIGS.dat | pass |
| chromium | failure and retry | truncated _framework/icudt_EFIGS.dat | pass |
| chromium | failure and retry | one changed bit in _framework/dotnet.native.wasm | pass |
| chromium | failure and retry | one changed bit in _framework/RCDS.Core.wasm | pass |
| chromium | failure and retry | one changed bit in _framework/icudt_EFIGS.dat | pass |
| chromium | failure and retry | blocked js/startup.js: loading message stays, reload recovers | pass |
| chromium | failure and retry | blocked css/app.css: result still correct | pass |
| chromium | failure and retry | missing js/startup.js: loading message stays, reload recovers | pass |
| chromium | failure and retry | missing css/app.css: result still correct | pass |
| chromium | failure and retry | truncated js/startup.js: loading message stays, reload recovers | pass |
| chromium | failure and retry | truncated css/app.css: result still correct | pass |
| chromium | failure and retry | every file of _framework missing | pass |
| chromium | failure and retry | stale loader from the server with new files | pass |
| chromium | failure and retry | older release in the browser cache, no-cache | pass |
| chromium | failure and retry | older release in the browser cache, max-age=600 | pass |
| firefox | files | 47 files as plain: status, encoding, type and decoded content | pass |
| firefox | files | 47 files as gzip: status, encoding, type and decoded content | pass |
| firefox | files | 47 files as br: status, encoding, type and decoded content | pass |
| firefox | paths | address without the last slash keeps its query | pass |
| firefox | paths | refresh keeps query and result | pass |
| firefox | paths | site home and Back to the result | pass |
| firefox | paths | another page of the site: 200 | pass |
| firefox | paths | client path in another case: 404 | pass |
| firefox | paths | missing file of the client: 404 | pass |
| firefox | paths | path below the client: 404 | pass |
| firefox | paths | folder above the client: 404 | pass |
| firefox | paths | missing page of the site: 404 | pass |
| firefox | paths | framework file in another case: 404 | pass |
| firefox | privacy | own host only, no client referrer, query only with the page | pass |
| firefox | cache | reload with no-cache sends no file twice | pass |
| firefox | cache | reload with max-age=600 sends no file twice | pass |
| firefox | failure and retry | blocked _framework/blazor.webassembly.js | pass |
| firefox | failure and retry | missing _framework/blazor.webassembly.js | pass |
| firefox | failure and retry | truncated _framework/blazor.webassembly.js | pass |
| firefox | failure and retry | blocked _framework/dotnet.js | pass |
| firefox | failure and retry | missing _framework/dotnet.js | pass |
| firefox | failure and retry | truncated _framework/dotnet.js | pass |
| firefox | failure and retry | blocked _framework/dotnet.native.js | pass |
| firefox | failure and retry | missing _framework/dotnet.native.js | pass |
| firefox | failure and retry | truncated _framework/dotnet.native.js | pass |
| firefox | failure and retry | blocked _framework/dotnet.runtime.js | pass |
| firefox | failure and retry | missing _framework/dotnet.runtime.js | pass |
| firefox | failure and retry | truncated _framework/dotnet.runtime.js | pass |
| firefox | failure and retry | blocked _framework/dotnet.native.wasm | pass |
| firefox | failure and retry | missing _framework/dotnet.native.wasm | pass |
| firefox | failure and retry | truncated _framework/dotnet.native.wasm | pass |
| firefox | failure and retry | blocked _framework/RCDS.Core.wasm | pass |
| firefox | failure and retry | missing _framework/RCDS.Core.wasm | pass |
| firefox | failure and retry | truncated _framework/RCDS.Core.wasm | pass |
| firefox | failure and retry | blocked _framework/icudt_EFIGS.dat | pass |
| firefox | failure and retry | missing _framework/icudt_EFIGS.dat | pass |
| firefox | failure and retry | truncated _framework/icudt_EFIGS.dat | pass |
| firefox | failure and retry | one changed bit in _framework/dotnet.native.wasm | pass |
| firefox | failure and retry | one changed bit in _framework/RCDS.Core.wasm | pass |
| firefox | failure and retry | one changed bit in _framework/icudt_EFIGS.dat | pass |
| firefox | failure and retry | blocked js/startup.js: loading message stays, reload recovers | pass |
| firefox | failure and retry | blocked css/app.css: result still correct | pass |
| firefox | failure and retry | missing js/startup.js: loading message stays, reload recovers | pass |
| firefox | failure and retry | missing css/app.css: result still correct | pass |
| firefox | failure and retry | truncated js/startup.js: loading message stays, reload recovers | pass |
| firefox | failure and retry | truncated css/app.css: result still correct | pass |
| firefox | failure and retry | every file of _framework missing | pass |
| firefox | failure and retry | stale loader from the server with new files | pass |
| firefox | failure and retry | older release in the browser cache, no-cache | pass |
| firefox | failure and retry | older release in the browser cache, max-age=600 | pass |
