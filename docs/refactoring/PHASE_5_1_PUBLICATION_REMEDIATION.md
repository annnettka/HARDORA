# Phase 5.1 publication blocker remediation

Baseline: clean `codex/compzona-refactor`, HEAD `1948ef0e4108c7594390054843df494371c35f19`. Phase 5 was committed before this task. This report supersedes its runtime/media blocker status without repeating the completed identity refactoring. No commit, push, repository initialization, deployment, history rewrite, live credential rotation or production-data operation occurred.

## 1. Private development repository

Implemented and verified:

- Both projects target `net10.0`; Microsoft ASP.NET Core/Identity/EF packages and the pinned EF CLI use **10.0.16**, Npgsql EF **10.0.4**. `global.json` requires stable SDK **10.0.405** or a newer stable .NET 10 feature band. Both runtime configurations require .NET/ASP.NET Core **10.0.16** minimum. Existing compatible xUnit/VSTest packages are retained.
- Removed the redundant explicit caching reference supplied by the shared framework. Restore exposed vulnerable transitive `Microsoft.Bcl.Cryptography` 10.0.2 through IdentityModel; an explicit compatible **10.0.16** reference resolves **GHSA-jhxf-6qff-p2jg**. No advisory was suppressed.
- Replaced unknown-rights raster UI references with **25 original geometric SVG symbols**. Payment choices retain their text and use a generic card symbol; software/social symbols do not copy third-party logos. Repaired seed/SEO image references and removed the Font Awesome CDN dependency.
- `frontend/admin/vite.config.js` serves shared public assets independently under the admin base path; favicon links respect that path. The admin no longer needs a running storefront origin for its placeholders.
- `frontend/shared/imageFallback.js` installs one root capture listener per SPA and removes it on unmount. Failed images render the labeled neutral placeholder without rewriting API/stored URLs, prices or order records. Empty product galleries use the same fallback. A self-referencing light icon-filter token was corrected; social symbols consume the theme filter.
- Development seed products are explicitly named HARDORA Demo and use the approved placeholder. The seed regression additionally proves existing catalog titles/images are not rewritten. Seeding remains Development-only and never updates an existing catalog.
- Added **ten real-browser media regressions** covering home, catalog families, details, favorites, comparison, checkout, empty galleries and admin assets. Gallery fixtures now use distinct approved images while retaining navigation assertions. The workbook journey reads the actual downloaded XLSX and retains all hidden-field assertions.
- Updated .NET CI setup, media validation, deployment runtime prerequisites, architecture/contribution/security guidance, README/setup and export/provenance tools. No server or GitHub setting was changed.

### Actual private results

All final listed suites execute without skips. Evidence is under ignored `.artifacts/phase-5-1/`.

| Gate | Actual final result | Evidence |
| --- | --- | --- |
| Backend tests, disposable PostgreSQL | **73 passed / 0 failed / 0 skipped** | `results/private.trx`, `private-backend.log` |
| Frontend units | **75 / 0 / 0** | `private-final-test-frontend.log` |
| Edge browser fixtures | **93 / 0 / 0** | `private-final-browser.log` |
| Edge production API/PostgreSQL journeys | **9 / 0 / 0** | `private-live.log`, `private-live-exit.json` |
| Debug / Release and analyzers | Both pass; zero warnings/errors | `private-backend.log`, `private-release.log` |
| Both SPA production builds | Pass; fresh builds in live runner | `private-live.log` |
| ESLint / Vue types / scoped formatting | Pass; formatting retains existing documented scopes | `private-final-frontend-exits.json`, `final-lint-exits.json` |
| Official npm audits, both graphs | Zero findings | `private-store-audit.json`, `private-admin-audit.json` |
| Official transitive NuGet audit | Zero findings | `private-nuget.json`, `private-dotnet-exits.json` |
| EF model / idempotent SQL | No pending model changes; generation passes | `private-ef-model.log`, `migration-review.sql` |
| Documented Windows demo startup | Pass against existing synthetic demo database; owned services stopped | `private-dev-smoke.log`, `private-dev-smoke-exit.json` |

The original private source **still fails strict publication hygiene on 78 tracked runtime-upload paths**. This is not counted as a passing private publication gate. Those files and the credential-bearing ancestry remain private; they are not deleted, untracked or included in the candidate.

### Runtime and database compatibility

A Microsoft-release-metadata SHA-512-verified portable SDK/runtime was installed only in the permitted tools workspace. System installations were not replaced. The original machine SDK 10.0.401/runtime 10.0.12 are below the new requirements; a normal terminal must select a current SDK/runtime or the verified portable tool directory. Private tool details are in `verified-sdk.json`; public instructions require current servicing rather than a machine-specific path.

[Microsoft support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) identifies .NET 10 as supported LTS. The [EF 9](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-9.0/breaking-changes), [EF 10](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/breaking-changes), [ASP.NET migration](https://learn.microsoft.com/en-us/aspnet/core/migration/90-to-100?view=aspnetcore-10.0) and [Npgsql 10 notes](https://www.npgsql.org/efcore/release-notes/10.0.html) informed review of migration ownership/model enforcement, provider query changes, runtime/tool paths and auth behavior. Actual PostgreSQL/HTTP suites verify the current application; they do not establish production-volume performance.

**All 49 migration/snapshot paths remain byte-identical.** EF reports no schema change and no new migration is required for this runtime upgrade. Pre-Phase-5 databases still need the existing additive Identity migration. Commerce mappings, database types, nullable sale semantics, concurrency tokens and API contracts are retained. Legacy-data/migration, workbook rollback, security/session/concurrency, inventory/idempotency and polling regressions run on .NET 10. The demo smoke also reuses its previous synthetic database. Production still requires representative-data staging, backup/restore rehearsal and an explicit cutover.

## 2. Sanitized public candidate

### Source and media

The final source-only export is a new outside-repository directory named **`hardora-public-candidate-phase51`**. Its full local path is supplied in the completion response/private evidence. `PUBLICATION_MANIFEST.json` records included digests, original source digests for transforms, exclusions and a canonical fingerprint. It contains no original `.git`, refs/history/stashes, ignored settings, credentials, runtime uploads, databases, dependencies, logs or build outputs. No repository is initialized.

The previous Phase 5 candidate fingerprint was `0a6171990da96a7f97f36e5f554d5a1ec2aef96910273e8f818135de7134afc5`; its storefront failed. Phase 5.1 resolves **28 distinct static asset references** without restoring excluded media. Data-driven API/user media retain actual browser fallback tests. Catalog, details/galleries, saved products, configurator, cart/checkout and admin workflows remain functional in both themes.

There are **79 digest-reviewed media files**: 25 new SVG symbols, two native HARDORA SVGs, one conceptual illustration, seven synthetic documentation PNGs and 44 synthetic visual expectations. All **52 PNGs have no textual/EXIF metadata chunks**. No third-party font files are bundled. Unknown-rights photos/icons/fonts and all runtime uploads are excluded regardless of extension/tracking state. The neutral fallback does not pretend to photograph a real product. [Media provenance](../publication/MEDIA.md) records the original/conceptual/synthetic groups and the owner license gate.

Export-only transformations replace historical reviews with ten explicitly synthetic records without photos and enable `publicationMode.js` so both SPAs visibly show **DEMO / PORTFOLIO**. Private application data is not silently replaced with fictional products. No database is copied or rewritten. Links to excluded historical reports become explicit notes.

### Independent verification

The manifest source was copied into a new verification directory **without Git metadata**. Both dependency graphs were installed with `npm ci` there; its own API/test projects were restored and built. Candidate backend/live tests use a separate fresh loopback PostgreSQL 16 cluster on **21140** with synthetic `compzona_test` / `compzona_live_test`; private verification uses **21139**. Candidate functional/live tests use Playwright's pinned **Chromium**, visual comparisons/captures use **Windows Edge**. No private build output or private test result substitutes for candidate evidence.

The publication images were recorded separately from the synthetic candidate, visually reviewed and frozen, then compared with **no update flags and maxDiffPixels 0**. Recording is not comparison evidence. All **86 older private visual PNGs** remain unchanged and excluded. Final runtime/test/configuration/tool bytes are reconciled with the independently tested copy; report/readme/security wording was finalized afterward. The final frozen export receives fresh media/hygiene/Gitleaks/manifest checks. Its fingerprint is deliberately not embedded in this report, which is part of the snapshot.

| Candidate gate | Actual final result | Independent evidence under `.artifacts/phase-5-1/` |
| --- | --- | --- |
| Backend PostgreSQL/security/unit tests | **73 passed / 0 failed / 0 skipped**; TRX total/executed/passed 73 | `candidate-results/candidate.trx`, `candidate-backend.log` |
| Frontend units | **75 / 0 / 0** | `candidate-test-frontend.log` |
| Chromium fixtures | **93 / 0 / 0** | `candidate-browser.log` |
| Chromium live API/PostgreSQL journeys | **9 / 0 / 0** | `candidate-live.log`, `candidate-live-exit.json` |
| Frozen Edge visual comparisons | **44 / 0 / 0**; no updates | `candidate-visual.log` |
| Documentation captures | **7 / 0 / 0** | `candidate-publication.log` |
| Archive-security tests | **6 / 0 / 0** | `candidate-archive-tests.log` |
| Debug / Release analyzer builds | Both pass; zero warnings/errors | `candidate-Debug-build.log`, `candidate-Release-build.log` |
| Both SPA builds / deterministic installs | Pass independently | `candidate-frontend-static-exits.json` |
| ESLint / types / scoped JS and C# formatting | Pass; existing documented scopes | Static exit files, `candidate-cs-format.log` |
| npm audits / transitive NuGet audit | Zero findings in both npm graphs and NuGet | `candidate-store-audit.json`, `candidate-admin-audit.json`, `candidate-nuget.json` |
| EF model / idempotent script | No pending changes; generation passes | `candidate-model.log`, `candidate-migration.sql` |
| API publish / artifact hygiene | Pass; local artifact only | `candidate-publish-exits.json` |
| Documented candidate demo startup | Fresh synthetic demo database; catalog through both proxies and admin auth verified | `candidate-dev-smoke.log`, `candidate-dev-smoke-exit.json` |
| Media / static resolution | **79 approved files / 28 references; zero findings** | `candidate-media.log`, final media check |
| Source hygiene / Gitleaks | Zero findings | Final source check and fully redacted scan |
| Manifest/source hashes / Markdown file links | Pass; no unmanifested/private/generated paths | `verify-public-manifest.py`, final validation JSON |
| Hosted Actions/CodeQL, external TLS/proxy, staging/deployment | **Not run** | Requires owner/infrastructure; no operational success claimed |

Suite totals are separate. No line/branch coverage percentage is claimed; captures and image comparisons do not increase backend totals. Unavailable hosted/operational checks are not counted as passed tests.

### Exploratory failures and corrections

- Initial restore found the BCL advisory/redundant reference; both were corrected before final clean builds/audits.
- Initial backend run: 72 passed / one obsolete seed-image assertion failed. The assertion now checks the approved SVG/demo name, with additional existing-data preservation checks. Final 73 pass.
- An incorrectly rooted exploratory Playwright command missed the configured browser. A media checkout fixture initially returned its old image. Correct project commands and explicit failing-media fixtures repaired setup; no application assertion was weakened.
- Two initial documentation captures timed out waiting for offscreen lazy images. Capture now starts requests and asserts actual loading without DOM image substitution. All seven final captures pass.
- Initial Chromium live run: eight passed / one workbook import failed with HTTP 400 for an empty file. The old test reused `response.body()` from the browser transport. A targeted diagnostic confirms **0 network-buffer bytes versus 8,782 bytes in the actual downloaded XLSX**. The test now imports the real download stream, asserts nonempty ZIP content and retains filename/status/hidden-field checks. A diagnostic initially read a response while a native dialog was open and timed out; it now closes that modal first. Full Chromium and Edge runs each pass nine; the targeted diagnostic adds one separately reported pass, not a tenth journey. No API/import validation, authorization or business data changed for this correction.
- Local helper syntax/occupied-port attempts did not run tests and are not represented as passes. No unrelated process was terminated.

## 3. Remaining owner approval and operational actions

- **Credential rotation is unperformed.** Rotate/revoke exposed PostgreSQL/admin/JWT/Telegram material and review affected logs/config/backups and other providers where applicable. Use the [rotation checklist](../publication/PUBLIC_RELEASE_CHECKLIST.md). Clean source/fresh history and zero matches do not revoke a credential.
- Establish source/contributor ownership, approve original/conceptual/synthetic media provenance and choose distribution terms. No blanket LICENSE or third-party right was invented. Excluded legacy media need no restoration to run this candidate.
- Observe actual hosted Verification/CodeQL/Windows visuals, configure branch protection/private reporting and production reviewer controls, and review dependency notices. Local actionlint is not a hosted result. Hosted Linux execution and runner font/browser differences remain unverified.
- Install current .NET 10 patches on actual hosts; verify supported OS, TLS/Nginx/proxy trust, SSH restrictions, runtime database permissions, backups/restores, monitoring and migration/recovery compatibility. No server was patched/deployed.
- Real Telegram delivery, payment processing, production-volume performance and full accessibility/platform certification were not tested. Existing MFA, process-local IP limits, image decoding/malware, audit/session retention and bearer/XSS limitations remain explicit Phase 5 debt.

## 4. Readiness to create a new public repository

**Locally buildable and independently verified; not owner-approved for public creation.** Storefront/admin/backend builds, available complete test suites, media resolution and source hygiene pass independently. The locally actionable runtime/media/export blockers are resolved. Ownership/license, rotation and hosted/operational decisions remain open.

Only the exact approved final export may form fresh history. The owner may first create a fresh private repository for hosted verification, then decide public visibility after approval. Never import the original ancestry, refs, stashes, private uploads or ignored data. No new repository/remote/commit/push is created here. [Publication checklist and future initialization instructions](../publication/PUBLIC_RELEASE_CHECKLIST.md).

## Changed-file groups and preservation

- Runtime: both projects, `global.json`, EF tool, live assembly path, .NET workflow setup and deployment prerequisites; historical migrations unchanged.
- Frontend: original SVGs/placeholder and icon consumers, shared fallback/demo notice, entry points, admin public/base paths, empty-gallery/SEO/seed references and limited icon theme correction.
- Tests: ten media fixtures, approved distinct gallery images, strengthened real-download workbook round trip, separate 44-image public namespace and seven refreshed synthetic captures.
- Publication: exporter, media/source/hash validators, per-file provenance, CI media check, README/contribution/security/architecture/progress/release documents.

Preservation verifies **78 private uploads, 49 migration/snapshot paths and 86 prior visual images byte-for-byte** against baseline. Catalog/order/cart/chat/notification/polling business services are not restructured. A complete private changed-path inventory and tested-input hashes remain in `.artifacts/phase-5-1/`; the public manifest lists every included path/digest. HEAD/index and production data remain unchanged.

Final inventory: **140 changed paths (61 tracked modifications, 79 new, zero deletions)**; **617 of 678 baseline paths remain byte-identical**. The candidate contains **493 source files plus its generated manifest/status**. Its startup intentionally retains the existing small seed scope: two demo systems; other families can be populated via admin, and real integration journeys provision their own synthetic configurator/peripheral data.
