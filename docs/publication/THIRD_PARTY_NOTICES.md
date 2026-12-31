# Third-party dependency and font notices

This is an attribution/review index, not a blanket application license or certification of complete redistribution compliance. Owner source/media approval remains outstanding. Preserve upstream copyright, license and NOTICE obligations when distributing approved source/binaries; review the exact deployed subset rather than treating build tools as deployed libraries.

## Recorded dependency metadata

[DEPENDENCY_LICENSE_INVENTORY.json](DEPENDENCY_LICENSE_INVENTORY.json) records 329 package entries: 283 across the two npm graphs (including platform/build packages and duplicates) and 46 restored API NuGet entries (including tools/transitives). It was generated from unchanged lock graphs and restored package metadata. No dependency version is changed by release preparation. Metadata declarations are evidence to review, not substitutes for upstream terms or owner rights.

| Component | Locked version | Recorded terms / upstream |
| --- | --- | --- |
| Vue | 3.5.44 | MIT; [vuejs/core](https://github.com/vuejs/core) |
| Vue Router | 4.6.4 | MIT; [vuejs/router](https://github.com/vuejs/router) |
| Vite | 6.4.6 | MIT; [vitejs/vite](https://github.com/vitejs/vite) |
| TypeScript | 5.9.3 | Apache-2.0; [microsoft/TypeScript](https://github.com/microsoft/TypeScript) |
| Playwright | 1.58.2 | Apache-2.0; [microsoft/playwright](https://github.com/microsoft/playwright) |
| ASP.NET Core / EF Core | 10.0.16 | MIT package metadata; [dotnet](https://github.com/dotnet) |
| Npgsql EF provider | 10.0.4 | PostgreSQL license metadata; [npgsql](https://github.com/npgsql) |
| ClosedXML | 0.105.0 | MIT; [ClosedXML](https://github.com/ClosedXML/ClosedXML) |
| Telegram.Bot | 22.9.5.3 | MIT metadata; [TelegramBots/Telegram.Bot](https://github.com/TelegramBots/Telegram.Bot) |

The complete inventory also includes ISC, BSD-2-Clause, BSD-3-Clause and BlueOak-1.0.0 declarations. Do not relicense these components as original HARDORA code. Bundled/minified frontend libraries and published API assemblies retain applicable notice requirements; approve/carry required texts with any eventual publicly distributed binary package. Source links and an SPDX expression alone do not establish that every NOTICE/copyright requirement is satisfied. This remains an owner release gate.

## Canonical visual inputs

Noto Sans, Noto Sans Symbols, Noto Sans Symbols 2 and Noto Sans Math are unmodified OFL-1.1 test fonts. Each font directory in `frontend/tests/visual/fonts/` includes its actual copyright/license. Exact upstream revisions/URLs, binary hashes and recorded notice normalization are in `frontend/tests/visual/environment.json`. Preserve those notices with source distribution. Noto Color Emoji remains part of the pinned test image with its own package notice. These test fonts are not imported into the production SPAs. No proprietary Windows font is redistributed.

Semgrep/Gitleaks/ShellCheck/actionlint and the Playwright image are pinned verification tools, not application runtime media; their own distributions/terms apply. No scanner source upload or telemetry is enabled for the Semgrep scan. The original application/brand/synthetic media decision remains separate: [LICENSING_DECISION.md](LICENSING_DECISION.md), [MEDIA.md](MEDIA.md).
