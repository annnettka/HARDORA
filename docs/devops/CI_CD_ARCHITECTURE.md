# Verification and delivery architecture

## Verification gates

The .NET 10 line remains: `global.json` selects SDK 10.0.405 or a newer stable 10.0 feature band; applications require .NET/ASP.NET Core 10.0.16 or newer servicing patches. Frontend verification checks approved media digests and asset resolution. Phase 5.3 establishes the owner-selected Linux/Chromium/Noto canonical visual target, preserving the historical Windows images. Initial independent export results remain in [Phase 5.1](../refactoring/PHASE_5_1_PUBLICATION_REMEDIATION.md); completed hosted outcomes are separately recorded in [Phase 5.2](PHASE_5_2_HOSTED_CI.md) and [Phase 5.3](PHASE_5_3_VISUAL_AND_SAST.md).

`verify.yml` runs on pull requests, main/develop/codex branch pushes and manual dispatch. Jobs have read-only repository access. Checkout does not persist credentials; all external actions are pinned to official-publisher commit SHAs resolved from their maintained tags. npm caches contain dependency downloads, not operational credentials.

| Job | Checks |
| --- | --- |
| Backend | Restore; Debug/Release analyzer builds; Security/All warnings-as-errors build and supported diagnostic controls; all tests against isolated PostgreSQL 16; scoped formatting; EF CLI/model/script checks; official NuGet vulnerability JSON |
| Frontend | Both deterministic installations, all units, lint, Vue types, scoped formatting, official npm audits, Chromium fixtures and real API/PostgreSQL journeys; live verification builds both production SPAs |
| Security | Checksum-pinned Gitleaks/actionlint, explicit ShellCheck, source hygiene, media digests, frozen initial provenance, canonical/historical image inventories, archive regressions, redacted source/full-history scans |
| SAST | Digest-pinned Semgrep CE, local reviewed JS/TS and Vue-script/template policies, positive/negative controls, exact source-target inventory, strict parser/findings failures; no network/token/telemetry during scanning |
| Visual | Reusable digest-pinned Linux/amd64 Playwright/Chromium job, checked OFL fonts, complete separate image namespace, capture readiness/glyph checks and zero-pixel comparison without updates |
| Package | Requires backend/frontend/security/SAST/visual success; main pushes or explicit maintainer manual verification; publish API/SPAs, check hygiene, record revision/digests, upload SHA-named archive with seven-day retention |

`codeql.yml` has scoped `actions: read`/`security-events: write` for future licensed C#/JS analysis and a fail-closed capability gate. The private personal Free repository returns disabled-scanning HTTP 403; native analysis/SARIF is not operational. Untrusted fork PRs do not run that write-enabled workflow. The separate bounded SAST job is usable without paid Code Security; its scope and limitations are explicit in Phase 5.3, not represented as CodeQL parity.

The old private ancestry **must fail** the full-history secret gate. The original private source also deliberately fails corrected hygiene checks on 78 tracked runtime-upload paths; none were deleted from the owner's working tree. The separate candidate excludes all of them. Do not add a blanket exception or copy the old data/history into the new public repository to make CI green. A clean public export starts a genuinely new proposed history after owner approval.

`visual.yml` defaults to the selected canonical Linux target and is called by Verification. Browser version, OS image digest, fonts, glyph coverage, DPR, scaling, viewport, motion, font/image readiness and animation state are controlled or asserted. Explicit manual recording creates separate review artifacts and is never comparison evidence. Historical Windows/Edge target selection remains available as a reference diagnostic; its incompatible historical expectations are not silently rewritten or certified portable.

Exact pass/fail/skip counts and complete hosted run links belong to their recorded commits in Phase 5.2/5.3 reports and PRs. Local lint or recording a new image set never substitutes for an observed hosted comparison run. Feature/manual artifacts cannot pass the unchanged delivery preflight, which requires a successful push-to-main run.

## Delivery — implemented, not hosted or deployed

The existing topology is retained: ASP.NET Core behind Nginx, two static SPAs, external persistent PostgreSQL and persistent upload storage. There was no existing Docker/VPS automation to assume was working. `deploy/` contains operator-reviewed systemd/Nginx/SSH-receiver templates, not a new Kubernetes/cloud platform.

`delivery.yml` is manual and restricted to main. It validates a numeric successful Verification run from a push to main, checks its exact SHA/workflow path, and downloads only that run's SHA-named artifact. Staging activates the immutable archive. Optional production promotion uses the same bytes and a production environment. Before promotion, the workflow checks for configured required reviewers with self-review prevention; missing/unreadable protection rules fail closed. The owner must still configure branch/environment restrictions and prevent administrative bypass.

SSH uses a minimal-scope environment-specific key and independently verified known_hosts. There is no trust-on-first-use, `StrictHostKeyChecking=no`, privileged fork event or deployment secret in PR jobs. The server key should be limited by a root-owned forced command and a service-specific sudo rule. Existing VPS assumptions provide no native OIDC provider; use short-lived credentials if the eventual host supports them. No real host/key/domain was added here.

The receiver rejects archive traversal/symlinks, verifies digests/revision, checks pending migrations, links persistent uploads, switches a release symlink and restarts only the API service. It does not apply production migrations or seed. A failed health check requires operator recovery; schema rollback is not automated or guaranteed. Root-owned runtime settings must use syntax compatible with the documented environment file and must stay outside releases.

## Requires owner action / blocks deployment

Provide and test real staging infrastructure, TLS certificates, Nginx syntax/paths, proxy trust, environment approvals, service users/filesystem permissions, private deployment credentials, database least privilege, monitoring, backup/restore and a supported .NET runtime. Rehearse the identity cutover and rollback compatibility. No SSH transfer, HTTPS smoke, real Telegram delivery, production migration or deployment has been performed. Full action-source/supply-chain trust and hosted runner differences are not established by YAML lint alone.
