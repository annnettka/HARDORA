# Phase 5.2 — hosted CI remediation

Scope: CI workflows, verification tooling and this record in the new **private** `annnettka/HARDORA` repository. Baseline is the clean root commit `b4682ebd7cd173dfa7d7978052c1fdd49ae2c334`. Business code, database/migrations, runtime/deployment settings, dependency graphs and media are unchanged. No merge, public visibility change, paid-feature activation or production deployment is performed.

## Verification failure: exact cause and correction

Complete failing job logs were retrieved privately from [initial Verification](https://github.com/annnettka/HARDORA/actions/runs/52836120486). The package block in `.github/workflows/verify.yml` contained:

```bash
(cd release && find . -type f ! -name SHA256SUMS -print0 | sort -z | xargs -0 sha256sum > SHA256SUMS)
```

The `find` exclusion intends to prevent self-inclusion. ShellCheck nevertheless sees the same literal file used inside the pipeline and its redirection, producing SC2094 at line 121. This is a confirmed lint failure, not evidence of an exploited vulnerability. Earlier Windows actionlint runs lacked the external ShellCheck executable; Ubuntu's actionlint invoked it and exposed the gap. [SC2094 guidance](https://www.shellcheck.net/wiki/SC2094) explains why separating output generation avoids pipeline file hazards.

The corrected command writes checksums to a newly created temporary file outside the enumerated release tree, waits for pipeline completion, then moves the completed file to `release/SHA256SUMS`. NUL-safe enumeration, sorted paths, the exclusion, error propagation, cleanup, artifact hygiene and archive creation remain. No SC2094 suppression or severity relaxation is introduced.

The security job explicitly requires ShellCheck, checks the CI installer and runs actionlint with inline ShellCheck enabled. It then executes current-source hygiene, approved-media validation, frozen publication provenance validation, six archive-validator tests, current-source Gitleaks and full-history Gitleaks. Failure still blocks packaging.

Backend/frontend job steps remain unchanged. Packaging retains `needs: [backend, frontend, security]` and normal success gating. A maintainer's explicit manual Verification run may validate a reviewed feature artifact before merge. Production delivery still accepts only a successful **push-to-main** Verification run; a feature/manual artifact cannot pass its existing preflight. No delivery workflow or production setting is changed.

## Publication manifest semantics

`PUBLICATION_MANIFEST.json` records the immutable initial sanitized export, not a rolling list of every future Git change. It remains byte-identical. `scripts/check-ci-publication.py` requires the clean HARDORA root commit, reconstructs its 495 files from Git blobs into a fresh temporary directory, and runs the original strict manifest/hash/path verifier from that immutable snapshot. It also rejects changes to the frozen ledger in the current tree. No old CompZona repository/history is read or imported.

Current commits are independently checked by tracked-source hygiene, approved-media digests and secret/history scans. New CI scripts/docs do not falsely claim to have existed in the Phase 5.1 export. The manifest step name and output explicitly identify historical provenance rather than claiming current-code identity with the old snapshot.

## CodeQL: two independent blockers

[Initial CodeQL](https://github.com/annnettka/HARDORA/actions/runs/52836120576) failed at the workflow-run API with `Resource not accessible by integration`. Its job declared `contents: read` and `security-events: write`, but omitted `actions: read`. That read permission is now scoped to the capability/analysis jobs; repository-wide defaults remain read-only. The matrix uses `fail-fast: false` so a future independent language failure does not hide the other result.

The owner-authenticated inspection also confirms a **User-owned private repository, GitHub Free**, and HTTP **403** from both code-scanning analyses and default-setup endpoints. The response says code scanning is not enabled. Fixing YAML permissions does not supply an entitlement. GitHub documents private code scanning as unavailable on Free/Pro; private access requires an eligible Team/Enterprise organization with Code Security. [Private-repository enablement](https://docs.github.com/en/code-security/reference/code-scanning/troubleshoot-analysis-errors/private-repository-enablement), [purchasing/plan requirements](https://docs.github.com/en/billing/how-tos/products/buy-advanced-security).

The workflow now checks actual code-scanning API access before downloading/running CodeQL. A non-200 result fails an explicitly named capability gate and reports **BLOCKED**, while language jobs are skipped. This is a failed workflow, not a green no-op, successful analysis or SARIF upload. Main pushes and trusted manual runs are supported; untrusted fork PR code never receives write-enabled CodeQL execution.

### Owner UI actions — if licensed private scanning is desired

1. Keep HARDORA private. On the current personal Free account, buying a personal Pro plan alone does not unlock private code scanning.
2. Consider an owner-approved transfer to a private repository in a Team/Enterprise organization with Code Security. Pricing, purchase, transfer and policy decisions require the owner; none are executed here.
3. In that repository, open **Settings → Security and quality → Advanced Security → Code Security**. Enable the feature if the control is available and permitted by organization/enterprise policy. If disabled by policy, ask the listed organization/enterprise administrator.
4. Retain this reviewed advanced `codeql.yml` setup rather than adding a duplicate default-setup workflow. Review Actions policies so declared job permissions are allowed; do not broadly change default token permissions to write.
5. In **Actions → CodeQL → Run workflow**, select the reviewed branch and rerun. Require a successful capability check, both language analyses and SARIF upload before claiming CodeQL is operational.

### Supported alternative while CodeQL is blocked

Existing .NET 10 SDK/Roslyn analyzers, dependency audits, ShellCheck/actionlint, hygiene/manifest checks, behavioral tests and Gitleaks continue to run. They are useful controls, not equivalent to completed CodeQL dataflow analysis.

An appropriate additional proposal is a pinned Semgrep Community CLI with reviewed local JavaScript/TypeScript rules, telemetry disabled and no source upload, plus the existing modern C# Roslyn analysis. Review rule licenses, parser coverage and false positives before enabling it. Semgrep CE's C# support is community-limited and is not full modern C# coverage; do not silently present it as CodeQL parity. [Semgrep CE language/support limits](https://docs.semgrep.dev/semgrep-ce-languages). No Semgrep result or new SAST coverage is claimed in this slice.

## Dependabot review inventory

The 18 open bot PRs below have ordinary dependency labels and no security advisory/CVE/GHSA mention in their bodies. The dependency-alert API returned 403, so absence of alerts is **not** claimed. Treat them as observed version updates until the owner checks security alerts/release notes. Do not merge automatically.

| PR | Update | Classification / review constraint |
| --- | --- | --- |
| [#1](https://github.com/annnettka/HARDORA/pull/1) | download-artifact 7.0.0 → 8.0.2 | Major CI action; review permissions/runtime/artifact compatibility |
| [#2](https://github.com/annnettka/HARDORA/pull/2) | setup-dotnet 5.4.0 → 6.1.0 | Major CI action |
| [#3](https://github.com/annnettka/HARDORA/pull/3) | checkout 6.1.0 → 7.0.1 | Major CI action; credential persistence/history behavior |
| [#4](https://github.com/annnettka/HARDORA/pull/4) | setup-node 6.5.0 → 7.2.0 | Major CI action/cache behavior |
| [#5](https://github.com/annnettka/HARDORA/pull/5) | upload-artifact 6.0.0 → 7.0.2 | Major CI action/artifact behavior |
| [#6](https://github.com/annnettka/HARDORA/pull/6) | admin Vue 3.5.44 → 3.5.48 | Routine patch, no verified advisory classification |
| [#7](https://github.com/annnettka/HARDORA/pull/7) | TS ESLint parser 8.72.1 → 8.77.0 | Routine tooling minor |
| [#8](https://github.com/annnettka/HARDORA/pull/8) | admin plugin-vue 5.2.4 → 6.1.2 | Major; coordinate Vite/Node peer compatibility |
| [#9](https://github.com/annnettka/HARDORA/pull/9) | vue-tsc 3.3.14 → 3.4.5 | Routine tooling minor |
| [#10](https://github.com/annnettka/HARDORA/pull/10) | admin Vite 6.4.6 → 8.4.6 | Major; review both SPA graphs/configuration together |
| [#11](https://github.com/annnettka/HARDORA/pull/11) | TypeScript 5.9.3 → 7.1.2 | Major; separate compatibility slice |
| [#12](https://github.com/annnettka/HARDORA/pull/12) | vue-router 4.6.4 → 5.7.7 | Major; route/scroll/navigation regressions required |
| [#13](https://github.com/annnettka/HARDORA/pull/13) | storefront Vue 3.5.44 → 3.5.48 | Routine patch; coordinate with admin Vue |
| [#14](https://github.com/annnettka/HARDORA/pull/14) | ClosedXML 0.105.0 → 0.105.1 | Routine pre-1.0 patch; workbook round trips/limits required |
| [#15](https://github.com/annnettka/HARDORA/pull/15) | dotnet-ef 10.0.16 → 11.0.1 | Major; conflicts with selected EF/.NET 10 LTS alignment |
| [#16](https://github.com/annnettka/HARDORA/pull/16) | BCL.Cryptography 10.0.16 → 11.0.1 | Major; current 10.0.16 already addresses the earlier advisory |
| [#17](https://github.com/annnettka/HARDORA/pull/17) | EF Tools 10.0.16 → 11.0.1 | Major; do not detach EF tools/runtime/provider versions |
| [#18](https://github.com/annnettka/HARDORA/pull/18) | Telegram.Bot 22.9.5.3 → 22.10.5.2 | Routine same-major update; polling/retry/chat regressions required |

Review order: verified urgent advisories first; then low-risk patch updates (#6/#13 together, #14), same-major tooling (#7/#9), Telegram (#18), reviewed/re-pinned CI action majors (#1–#5), then dedicated frontend major migrations (#8/#10/#11/#12). Defer .NET/EF/BCL 11 updates (#15–#17) unless a separate approved runtime/provider migration justifies them. For every update, inspect release/advisory evidence and run affected/full gates; version novelty alone is not a security fix.

## Validation and remaining gates

Baseline SC2094 was reproduced locally using checksum-verified ShellCheck 0.12.0 and actionlint 1.7.12. The revised workflow and installer pass both tools, without suppressions. Publication provenance, current source/media checks and six archive-security tests run locally; checksum generation is exercised with filenames containing spaces and a stale checksum file. Negative manifest controls verify tampered/unmanifested source is rejected.

The first CI fix commit `405fbaff9486729b935e18dd6449b92658c00fd0` has these completed hosted results:

| Run | Observed result |
| --- | --- |
| [PR Verification](https://github.com/annnettka/HARDORA/actions/runs/52840788243) | Backend, frontend and security pass; package intentionally skipped on PR events |
| [Manual feature Verification](https://github.com/annnettka/HARDORA/actions/runs/52840824237) | Backend, frontend, security and package all pass |
| [CodeQL capability](https://github.com/annnettka/HARDORA/actions/runs/52840838003) | Failed/blocked capability gate; analysis skipped; no SARIF success |
| [Windows visual](https://github.com/annnettka/HARDORA/actions/runs/52840851501) | **7 passed, 37 failed, 0 skipped**; comparison failure retained |

Completed hosted totals are 73 backend tests (TRX independently inspected), 75 frontend units, 93 browser fixtures and nine live API/PostgreSQL journeys, all with zero failed/skipped tests in those suites. Both Debug/Release builds have zero warnings/errors, both SPA production builds succeed, EF reports no pending model change, and both npm graphs and the NuGet audit report zero vulnerable entries. Security runs all stated gates including six archive regression tests. These results belong to the recorded commit, not an untested future source tree.

The manual package artifact's GitHub ZIP digest matches its metadata. Separate local inspection of the downloaded artifact passes the existing metadata/path validator, verifies all **103** content digests across **104** regular files, confirms the API/storefront/admin and revision, and finds no forbidden private paths or populated runtime-secret fields. No artifact is executed or deployed.

Windows diagnostics contain all 37 expected/actual/diff image sets. Each failed pair has matching dimensions. Application source and all frozen images are byte-identical to the initial commit; the failures are stable nonzero pixel differences under the strict existing `maxDiffPixels: 0` comparisons, not missing baselines or failed browser startup. Host/local rendering parity is not established, and a particular browser/font cause is not yet proven. The workflow records Edge/OS versions and font digests for investigation and preserves failure-only diagnostic artifacts. No image, threshold, screenshot assertion or application styling is changed. Treat hosted Windows visual portability as unresolved rather than accepting a new baseline automatically.

The associated PR/final private evidence report records subsequent exact-commit runs after the diagnostic addition. No hosted pass is inferred from local checks; the unchanged CodeQL workflow remains blocked unless owner settings/entitlement change.

Remaining public-release gates include an owner-approved CodeQL/SAST decision, Windows visual portability, source/media license approval, historical credential rotation and documented real staging/TLS/backup/restore validation. No rotation, license approval or operational success is implied by this CI change. PR review/merge remains an explicit owner decision.
