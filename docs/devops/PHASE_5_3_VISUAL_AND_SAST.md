# Phase 5.3 — reproducible visuals and practical SAST

Status: Phase 5.3 engineering remediation was verified on implementation commit `4d85a62e8655d1aea8c4ab1be484b9c4b9ee5d67`, with actual hosted comparison and full package success. [PR #19](https://github.com/annnettka/HARDORA/pull/19) has since been squash-merged. [PR #20](https://github.com/annnettka/HARDORA/pull/20) now targets current `main`; its Phase 5.3 commits were rebased without replaying Phase 5.2. Owner review/merge of #20 remains pending. HARDORA remains private. No original CompZona history or deployment is introduced. The runs below retain their original tested commit identities; subsequent exact-head checks are recorded on PR #20.

## PR #20 ancestry reconciliation

The fetched `main` squash commit is `d6a2edfac8af3f1886aeb833fdae7b90851e3164`. Its tree `08fba646e9b8ae33c4bf7730b3f5e9254b360c52` exactly matches the old Phase 5.2 tip `f3938bf6cb0024ad3a9161ffa73d6250fc2e58fb`; Phase 5.2 is fully present. Retargeting the stacked branch alone left a merge base at the sanitized initial commit and made GitHub show 14 commits/85 files.

Only the 12 commits after that old Phase 5.2 tip were replayed onto the squash commit using `git rebase --onto`. There were no conflicts. Before this documentation correction, the entire resulting Git tree `7554b2726dba8ce36bf328c185198e815fd9a284` and all 571 tracked file hashes were identical to the previously verified head `93f91857a68d3f40a43ec3e3ec1b2447c415f593`; all 12 patches matched in `git range-diff`. This documentation correction was included in the final documentation commit.

The PR contains the intended 82 Phase 5.3 paths (eight modified, 74 added). The three Phase 5.2-only paths no longer appear: `.github/workflows/codeql.yml`, `docs/devops/PHASE_5_2_HOSTED_CI.md`, and `scripts/check-ci-publication.py`. Shared workflow files retain their Phase 5.2 base plus only the Phase 5.3 delta. Historical capture/run SHAs and immutable media/provenance hashes remain unchanged. The pre-rebase branch is preserved locally; no backup history is pushed.

## Confirmed baseline

Phase 5.2 strict Windows comparisons completed twice with 7 passed, 37 failed and no skipped cases. All 37 failed pairs have equal image dimensions. Windows Server 2022/Edge 159.0.4402.55 differs from the local build 26300/Edge 159.0.4402.78; all four inspected Segoe/Arial font hashes differ. Source/styles and frozen images were unchanged. Stable pixel differences and environment drift are established; a single causal font/browser setting was not isolated. Initial artifacts remain private and unchanged.

## Canonical target selected by the owner

The owner explicitly selected the reproducible Linux/Chromium target for Phase 5.3. The existing Windows expectations remain historical references. New expectations will use a separate `hardora-canonical-v1` namespace and be reviewed side by side before inclusion.

The official Playwright 1.58.2 Noble image is pinned to `sha256:6446946a1d9fd62d9ae501312a2d76a43ee688542b21622056a372959b65d63d`, Linux/amd64. Chromium is 145.0.7632.6/revision 1208, matched to the existing lockfile; no browser/dependency upgrade is hidden in this change. Fontconfig discovers only unmodified Noto Sans, Symbols, Symbols 2 and Math from exact Google Fonts commits, plus the pinned image's OFL Noto Color Emoji. All font hashes, source URLs and bundled copyright/license notices are in `frontend/tests/visual/environment.json` and its font directories. OFL text trailing whitespace normalization is recorded separately from original hashes; font binaries are unmodified. No proprietary Windows font is redistributed or application styling changed.

The same 44 scenarios keep strict zero-pixel expectations. Comparison cannot update images. Explicit manual recording is labeled capture, not verification. Controls include DPR 1, scale 1, fixed desktop/mobile viewports, sRGB, existing fixed clock/locale/timezone, reduced motion, font readiness, image readiness, asset failures and animation state. Per-case diagnostics record actual browser/font use and metrics. Every visible text character must be present in the controlled font charsets; initial recordings with missing arrow/emoji glyphs were rejected rather than accepted as expectations.

Playwright 1.58.2 ignores the old top-level test `reducedMotion` option: its adapter does not forward it into context options. Supported `contextOptions` and explicit emulation now assert actual reduced motion. Finite animations finish and infinite animations pause at their initial frame, matching the existing screenshot animation policy; readiness awaits settlement. Transparent hover and off-canvas images are distinguished from painted images without changing DOM, styles or application image loading. Three real-browser controls cover image visibility and animation readiness.

Engineering review inspected all 44 historical/canonical pairs in 11 contact sheets and retained a three-panel report with original Phase 5.2 hosted actuals/pixel diffs. The committed [side-by-side report](PHASE_5_3_VISUAL_REVIEW.html) displays original PNGs. Noto metrics, some mobile wrapping, native file-picker labels and emoji artwork differ; this is an explicit new target, not Windows pixel equality. Owner selected the environment; owner PR approval of the resulting expectations remains pending.

The accepted recording is [run 52861404301](https://github.com/annnettka/HARDORA/actions/runs/52861404301), commit `e79198f5c5a01d6df5589e2cdebbffd0e11ea003`: 44 capture cases plus six readiness executions passed. Its artifact SHA-256 is `fe3162b9e31896338c8ff57fb397cba191a6c7527dfa7246bfdb0ba9a090299c`, verified against GitHub's artifact digest before importing exact bytes. `expectations.json` freezes every imported hash. `check-canonical-assets.py` verifies 44 new images and all 44 historical hashes against the immutable initial publication manifest; seven isolated regression controls reject corruption, omissions, additions and duplicate ledger entries. Recording success is not comparison success.

## Bounded security analysis

Semgrep CE 1.190.0 is pinned by digest `sha256:7addb2e70ff1a67e571b3b5ace219c6148b3cb0ba533008a6e1cf5d6ef164402`. Seven original local policies check dynamic code execution, dynamic DOM HTML injection, shell-command execution, spawn shell mode, disabled TLS validation, wildcard postMessage and Vue raw HTML directives. Positive/negative fixtures exercise actual JavaScript, TypeScript and Vue handling. The application scan covers frontend source/admin/shared modules and Node scripts, and fails on findings, parser errors or missing expected source paths. It is a small syntactic security policy set, not complete vulnerability/dataflow analysis or proof of absence of XSS/injection.

The scanner downloads public tool bytes before mounting source, then runs with `--network none`, read-only source/root filesystem, dropped capabilities, no application token, explicit OSS mode, metrics off, version checking off and inline suppressions disabled. Local rules only; no registry rules, login, remote source upload or paid Code Security integration. Reports remain private artifacts. Scanner/control failures are not downgraded or ignored.

Current CE no longer supports native Vue parsing (removed in 1.93, despite stale language-table descriptions). The existing locked Vue compiler parses every SFC; script blocks are staged as JS/TS with original line numbers, while raw templates remain targets for the directive policy. Malformed/external/unsupported script blocks fail preparation. Template JavaScript expressions and cross-function/component taint are outside this small policy set. Two non-emitted declarations (`frontend/src/env.d.ts`, `frontend/src/global.d.ts`) are explicitly inventoried/validated with TypeScript and belong to the required frontend type gate, not runtime SAST coverage; the latter uses an import type CE cannot parse. Every staged runtime target must appear in the scanner report, and any remaining parser error still fails. Four frontend unit controls verify the extraction/declaration behavior.

Hosted execution also exposed default-ignore exclusions that could produce a zero-target control run. Explicit project-root/include handling and exact target inventories now fail on such omissions. The verified scanner executed 206 targets from 152 executable source files, including 63 Vue SFCs; 13 positive controls and reviewed negatives passed, with zero application findings and parser errors. Exact-commit evidence is below.

The backend adds SDK Roslyn `AnalysisModeSecurity=All` with warnings as errors and insecure/secure token-randomness controls (CA5394). Existing normal analyzer builds, backend tests, dependency audits, Gitleaks current/full history, workflow/shell validation, media/provenance/hygiene and archive tests remain. Formatting/maintainability checks remain separate from security claims. Roslyn checks compiled application code and supported .NET API patterns; this does not establish cross-service business/auth correctness or full modern C# taint coverage. An exploratory unsafe-XML fixture did not produce CA3075 on this SDK even with Security/All enabled; XML detection is not claimed. The final controls use a confirmed supported diagnostic without disabling any security rule.

Native private CodeQL remains blocked on the personal Free repository. Its honest failed capability gate and owner entitlement instructions are unchanged. This bounded free SAST provides an independent engineering gate; it does not make CodeQL operational or claim equivalent coverage.

## Verification and release status

Local final-image checks passed: 79 frontend units, ESLint, both Vue type configurations, both production builds, three browser readiness controls, the existing six-file formatting check, actionlint with ShellCheck, seven image-verifier controls, six archive-validator controls, 131 media/license inputs with 28 static references, frozen initial provenance, current-source hygiene and redacted source/history Gitleaks. Roslyn Security/All and its two controls also ran locally. The full Linux canonical comparison, disposable PostgreSQL tests and offline Semgrep scan ran on hosted infrastructure; local Docker was stopped and unrelated local containers were not started. Package requires backend, frontend, security, SAST and canonical visual success. Existing delivery still accepts only successful push-to-main verification; no delivery workflow was executed.

All three runs below completed at implementation commit `4d85a62e8655d1aea8c4ab1be484b9c4b9ee5d67`:

| Hosted run | Observed completed result |
| --- | --- |
| [PR Verification 52863838719](https://github.com/annnettka/HARDORA/actions/runs/52863838719) | Backend, frontend, security, SAST and canonical visuals passed. Package intentionally skipped for PR events. |
| [Manual Verification 52863855989](https://github.com/annnettka/HARDORA/actions/runs/52863855989) | All five required gates and dependent package passed. |
| [Independent comparison 52863860983](https://github.com/annnettka/HARDORA/actions/runs/52863860983) | 50 passed: all 44 actual image comparisons plus six readiness executions. `--update-snapshots=none`; no recording. |

| Verification | Passed | Failed | Skipped / scope |
| --- | ---: | ---: | --- |
| Backend xUnit / real disposable PostgreSQL | 73 | 0 | 0; downloaded TRX confirms all 73 executed |
| Frontend units | 79 | 0 | 0 |
| Browser fixtures | 96 | 0 | 0 |
| Live production-build/API/PostgreSQL journeys | 9 | 0 | 0 |
| Canonical visual + readiness | 50 | 0 | 0; 44 images, three controls in each theme |
| Semgrep positive controls | 13 | 0 | All seven policies covered; reviewed negative cases also verified |
| Image integrity regression controls | 7 | 0 | 0 |
| Archive regression controls | 6 | 0 | 0 |
| Roslyn randomness controls | 2 | 0 | Unsafe CA5394 rejection and secure acceptance |

Debug and Release solution builds and Security/All API build passed with zero warnings/errors. Both SPA production builds, ESLint, both Vue type configurations, scoped frontend/backend formatting, EF model consistency and idempotent migration script generation passed. No migration was changed or applied to production. Official npm audits for both graphs and NuGet transitive audit report zero vulnerabilities. Security ran ShellCheck, actionlint (including inline shell checking), source/history Gitleaks, 571-path current hygiene, initial manifest provenance, 131 media hashes, image inventories and archive controls. Security and maintainability outcomes are separate; zero findings is limited to the checks described here.

The historical Windows diagnostic job is conditionally skipped when the owner-selected canonical target runs; no canonical test is skipped. Historical Windows pixel parity remains unclaimed. Native private CodeQL remains blocked and is not included in passed SAST totals. No new CodeQL scan/SARIF success is asserted.

The independent comparison artifact's GitHub ZIP digest was verified (`7dd38cf876bd169b3de47deb9313e23fc8aede39232cfef81a5353415d7c1c99`). Its 44 PNGs match the frozen ledger, all 44 capture-readiness records pass (DPR/scale/motion/fonts/images/animations/glyph coverage), all 44 asset diagnostics have no failures, and no pixel-diff failure images exist. The manual package artifact digest also matches GitHub (`429ffd9f488ef9cda47bc671828c8026e3fa79932255bced77a5041a3e58710e`). Separate local inspection validated paths/metadata/revision, all 103 content hashes across 104 regular files, presence of API/storefront/admin and absence of forbidden private paths/populated runtime secret fields. No package was executed or deployed.

Changed groups: `.github/workflows/{verify,visual}.yml`; `frontend/playwright.canonical.config.js` and package scripts (no dependency/lock changes); visual fixture/spec/readiness controls, controlled fonts/config/environment/expectations and 44 separate PNGs; `security/semgrep/` local rules/controls; `scripts/{prepare-sast.mjs,run-sast.sh,check-sast-results.py,test-roslyn-security.py,check-canonical-assets.py,test-canonical-assets.py}`; extraction unit tests; README, CI architecture, this report, side-by-side HTML and media provenance. Production backend, database migrations, SPA application source/styles, product data, API contracts and original media are unchanged.

The complete Phase 5.3 diff against `f3938bf6cb0024ad3a9161ffa73d6250fc2e58fb` contains 82 paths: eight modified and 74 added. Hash comparison independently confirmed all 316 protected application/deployment/lock paths byte-identical, all 44 historical image hashes unchanged and the original 79 media-ledger entries preserved. The sanitized initial commit remains the single Git root. Original private uploads/tree were untouched.

## Reproduction and review

Run the canonical workflow manually with `target: canonical`, `record: false`, or use Verification. Local reproduction requires the exact digest-pinned Linux/amd64 image, not a host browser. See [canonical inputs](../../frontend/tests/visual/README.md). Never use `record: true` as a release gate. Historical Windows comparison is retained as a manual diagnostic and is not claimed green or disabled through higher thresholds.

References: [Playwright container/version guidance](https://playwright.dev/docs/docker), [Semgrep metrics](https://docs.semgrep.dev/metrics), [Semgrep CLI controls](https://docs.semgrep.dev/cli-reference), [Vue support removal](https://github.com/semgrep/semgrep/issues/1751), [SDK analyzer modes](https://learn.microsoft.com/en-us/dotnet/core/project-sdk/msbuild-props#analysismode). Native private CodeQL entitlement and owner Settings instructions remain in the Phase 5.2 report.

Remaining public-release decisions include source/media ownership and distribution approval, historical credential rotation, repository protection/reporting, owner review of the separate expectations/PR #20 and real staging/TLS/proxy/backup/restore/monitoring verification. No rotation or global licensing approval is claimed. Native private CodeQL requires a supported entitlement if the owner wants that additional analysis; this free bounded scanner is not equivalent coverage. Browser fixtures do not certify every browser, accessibility outcome, real Telegram delivery, production traffic or operational recovery. No paid feature, visibility change, automatic merge, production deployment or production data change is authorized by this work.
