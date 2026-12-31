# HARDORA technical identity and focused security hygiene

Base: `d783e694eb1668e019684fad8270355b0d83cee7` from `origin/main`. Work belongs to `refactor/hardora-technical-rebrand`. Only the independently sanitized repository is in scope. No original private repository files/history, production data, deployment, release publication or visibility changes are authorized here.

## Implemented

- `Hardora.sln`, `backend/Hardora.Api/Hardora.Api.csproj` and `backend/Hardora.Api.Tests/Hardora.Api.Tests.csproj`; API assembly/root namespace `Hardora.Api`, matching tests and HTTP scratch file. Existing solution/project GUIDs are preserved.
- C# namespaces, migration CLR entity identities, project references, test host discovery, build/publish commands, Vite environment names, fixture database guards, npm package identities, Dependabot paths and service/receiver assembly names consistently use the new technical identity. Runtime/dependency versions remain unchanged.
- Current README, contributor instructions, architecture, admin authentication and deployment instructions use the new paths. Release records, earlier audits and the frozen initial publication manifest retain their historical meaning.
- One browser-storage boundary migrates existing favorites, comparison, configurator IDs, tab-only administrator token, checkout idempotency/confirmation and chat-open preference. New writes use branded keys. Failed migration writes preserve readable old state. Logout/reset remove both identities, and chat cleanup removes old/new personal state instead of migrating it.
- New guest-chat cookies use the new name; the existing authenticated cookie remains accepted within its existing digest/age checks. Revocation invalidates the database capability and expires both names. Authentication/authorization and Identity provisioning are preserved.
- The branded seven-percent coupon is accepted alongside existing coupons. Existing request normalization and pending-checkout fingerprints are retained. Telegram's distributed advisory-lock identity remains unchanged so mixed-version pollers cannot acquire independent locks.
- `scripts/check-technical-branding.py` checks every tracked UTF-8 source/document/configuration file and tracked path against the exact reviewed residual inventory. CI rejects unexplained additions/removals or missing canonical project paths. The inventory records every retained occurrence by exact path, line and technical justification, without copying source values.

## Compatibility and operator considerations

Historical migration filenames/IDs, database trigger/function identifiers and SQL remain unchanged. Only CLR namespaces/type identities are renamed. Renaming existing SQL objects inside historical migrations would make fresh and upgraded databases disagree and could break rollback commands. No new database migration is introduced.

New example/default JWT issuer and audience use the new brand. An existing installation must retain its explicitly configured issuer/audience/signing key to keep already issued sessions valid; claim validation remains strict. A coordinated claim cutover expires old tokens and must be planned separately. Deployment secrets are never read/copied by this task.

The development user-secrets identifier follows the renamed API project. Developers must explicitly supply their local environment settings or provision the renamed project's private user-secrets store. The public example file contains placeholders only. There is no automatic copying or printing of private configuration. Test environment variables and strictly guarded disposable database names are renamed together. Existing demo databases, uploads and administrator provisioning remain intact.

## Evidence

Local results are recorded separately from hosted results. Initial/final logs and synthetic upgrade artifacts are retained outside the repository in the task evidence directory; no database dump or test credential is staged.

- Frontend: 86 unit tests, zero failed/skipped; ESLint, Vue type checking, formatting and both production builds pass.
- Browser fixtures: 96 passed, zero failed/skipped.
- Backend: 78 passed, zero failed/skipped; Debug/Release builds and Roslyn security controls pass. EF pending-model check passes. Final rerun after preserving immutable SQL identifiers passed; generated idempotent SQL is byte-for-byte identical to the captured base. All 49 historical migration files differ only in CLR naming.
- Live API/browser/PostgreSQL: nine passed, zero failed/skipped on disposable infrastructure; final rerun passed.
- Cross-version upgrade: the captured base API created a synthetic database/account/product/chat; the renamed API reported no pending migrations and a repeated migration left the full schema/data dump unchanged. The existing password hash, issued JWT/revocable session, guest cookie and product were accepted. Explicit issuer/audience settings were retained. Both disposable clusters were stopped.
- Dependency graphs: lockfile comparison proves only the root package names changed. Deterministic installs and official npm audits run for both applications; no dependency update is bundled into the rebrand.
- Visual preservation: no Vue templates, CSS, public images, fonts or screenshot expectations are changed. All 146 checked public/visual/release-record paths match their base hashes. Pinned hosted canonical comparisons pass: 50 tests (44 image comparisons and six controls), zero failures/skips. Downloaded evidence verifies all 44 approved image hashes/readiness records, zero missing glyphs, failed assets or pixel-failure images. Local Docker is unavailable, so no local canonical comparison or local Semgrep container pass is claimed.
- Security: source/history Gitleaks, structured historical-configuration review and accessible ignored-tree scan found no confirmed real credentials. Detailed scope and owner actions are in [the redacted security report](../security/TECHNICAL_REBRAND_HYGIENE.md).

### Observed hosted verification

Implementation commit: `bae79c4ca3d437abbdd7f4e9a68628a0b2e7484f`.

| Gate | Observed result |
|---|---|
| [PR verification](https://github.com/annnettka/HARDORA/actions/runs/53014588597) | Completed **success**: backend, frontend, security, SAST, canonical visuals. |
| [Manual verification and package](https://github.com/annnettka/HARDORA/actions/runs/53014589145) | Completed **success**, including the required-dependency-gated package job. |
| Backend | **78 passed / 0 failed / 0 skipped**, from hosted TRX and complete job log; Debug/Release and Roslyn security builds, formatting, EF checks and NuGet audit pass. |
| Frontend | **86 unit + 96 browser fixture + 9 live tests passed**, zero failed/skipped; lint, Vue type checks, formatting, deterministic installs and both npm audits pass. |
| Visual | **50 passed / 0 failed / 0 skipped** in the approved pinned Linux/Chromium environment. No expectation update. |
| Semgrep CE | Seven reviewed rules, 153 application source files expanded to 207 scan targets; **0 application findings / 0 parser errors**. All 13 expected positive-control findings validated. Network/metrics disabled. This is focused rule coverage, not full vulnerability coverage. |
| Packaging | Both production SPAs and `Hardora.Api` publish successfully. Downloaded archive has 105 regular files, 104 verified content checksums, no private/debug/source-map paths or populated runtime secrets. All 591 source-manifest entries match the exact committed Git blobs; GitHub artifact digests match. Extracted package Gitleaks and release hygiene pass. No deployment. |
| Source/history | Current source, bundles and archive: no leaks. Local all-ref history: 51 reachable commits, no leaks. Structured configuration history and redacted contact review of 704 text versions found no unexplained credential/contact values. |
| Windows local startup | Fresh Git archive, both `npm ci` installs and `node scripts/dev.mjs --smoke` pass with isolated demo PostgreSQL. Initial attempt safely refused an occupied test port; retry after fixture teardown passed. No unrelated process was stopped. |

The Windows historical visual job is **conditionally skipped**, because the owner selected Linux as canonical. The PR package job is **conditionally skipped** by policy; the manual package job above actually ran and passed. These are workflow conditions, not passed tests. Private native CodeQL remains unavailable (API 403, Free account/code scanning not enabled); it is not reported as passed.

A report-only follow-up commit records this completed evidence; its GitHub checks must also finish before the final task handoff. The PR stays open for owner review.

## Boundaries and remaining release actions

The case-insensitive scan found 305 reviewed occurrences across 19 files and zero legacy file/directory names, including an additional filename walk through ignored generated/vendor directories. The [exact residual inventory](LEGACY_REFERENCE_INVENTORY.json) contains compatibility identities, regression inputs, immutable publication provenance and historical documentation only. No active build/project/deployment/UI brand reference is left unexplained.

The existing `v1.0.0` draft and release-note/checklist files remain unchanged. The rebrand does not approve media licensing, revoke historically exposed operational credentials, enable paid private CodeQL, configure protected environments or certify a production deployment. Those existing owner release blockers remain. Current clean scans are not evidence of revocation in the excluded private predecessor.
