# Verification and delivery architecture

## Implemented and locally validated

Phase 5.1 updates all backend/CodeQL/package SDK setup steps to the stable .NET 10 line. `global.json` selects SDK 10.0.405 or a newer stable 10.0 feature band; applications require .NET/ASP.NET Core 10.0.16 or newer servicing patches. Frontend verification additionally checks approved media digests and static asset resolution. The separate Windows visual job uses the synthetic `hardora-publication` expectations; historic private images are excluded from the source export. Local candidate results are reported separately in [Phase 5.1](../refactoring/PHASE_5_1_PUBLICATION_REMEDIATION.md); these changes do not establish a hosted run.

`verify.yml` runs on pull requests, main/develop/codex branch pushes and manual dispatch. Jobs have read-only repository access. Checkout does not persist credentials; all external actions are pinned to official-publisher commit SHAs resolved from their maintained tags. npm caches contain dependency downloads, not operational credentials.

| Job | Checks |
| --- | --- |
| Backend | Restore; Debug and Release/analyzer builds; all tests against an isolated PostgreSQL 16 service; scoped whitespace formatting; pinned EF CLI/model/snapshot/idempotent-script checks; official NuGet vulnerability JSON checked for findings |
| Frontend | Both deterministic installations, all units, lint, Vue types, scoped formatting, official npm audits, Chromium fixtures and real API/PostgreSQL journeys; live verification builds both production SPAs |
| Security | Checksum-pinned Gitleaks/actionlint downloads, workflow validation, candidate-tree hygiene, redacted source scan and full proposed-history scan |
| Package | Only successful verified pushes to main; publish API/static SPAs, check artifact hygiene, record exact revision and per-file digests, upload an immutable SHA-named archive with seven-day retention |

`codeql.yml` analyzes C# and JavaScript on trusted main pushes/manual main runs. Its isolated job has `security-events: write`; untrusted fork PR code never runs in that write-enabled context. PR builds retain ordinary analyzers/read-only checks. CodeQL availability/licensing and repository feature settings require owner confirmation.

The old private ancestry **must fail** the full-history secret gate. The original private source also deliberately fails corrected hygiene checks on 78 tracked runtime-upload paths; none were deleted from the owner's working tree. The separate candidate excludes all of them. Do not add a blanket exception or copy the old data/history into the new public repository to make CI green. A clean public export starts a genuinely new proposed history after owner approval.

`visual.yml` is an explicit Windows/Edge workflow for platform-specific reviewed expectations. Linux Chromium fixture tests are separate; Windows PNGs are not silently regenerated on Linux. A hosted Windows run is still required before its visual environment can be certified.

Local evidence includes actual command executions and actionlint, not an `act` simulation or a GitHub-hosted run. No hosted Actions run was triggered/observed during this task. Final pass/fail/skip counts and exceptions are in Phase 5 (private historical reference omitted from this source export).

## Delivery — implemented, not hosted or deployed

The existing topology is retained: ASP.NET Core behind Nginx, two static SPAs, external persistent PostgreSQL and persistent upload storage. There was no existing Docker/VPS automation to assume was working. `deploy/` contains operator-reviewed systemd/Nginx/SSH-receiver templates, not a new Kubernetes/cloud platform.

`delivery.yml` is manual and restricted to main. It validates a numeric successful Verification run from a push to main, checks its exact SHA/workflow path, and downloads only that run's SHA-named artifact. Staging activates the immutable archive. Optional production promotion uses the same bytes and a production environment. Before promotion, the workflow checks for configured required reviewers with self-review prevention; missing/unreadable protection rules fail closed. The owner must still configure branch/environment restrictions and prevent administrative bypass.

SSH uses a minimal-scope environment-specific key and independently verified known_hosts. There is no trust-on-first-use, `StrictHostKeyChecking=no`, privileged fork event or deployment secret in PR jobs. The server key should be limited by a root-owned forced command and a service-specific sudo rule. Existing VPS assumptions provide no native OIDC provider; use short-lived credentials if the eventual host supports them. No real host/key/domain was added here.

The receiver rejects archive traversal/symlinks, verifies digests/revision, checks pending migrations, links persistent uploads, switches a release symlink and restarts only the API service. It does not apply production migrations or seed. A failed health check requires operator recovery; schema rollback is not automated or guaranteed. Root-owned runtime settings must use syntax compatible with the documented environment file and must stay outside releases.

## Requires owner action / blocks deployment

Provide and test real staging infrastructure, TLS certificates, Nginx syntax/paths, proxy trust, environment approvals, service users/filesystem permissions, private deployment credentials, database least privilege, monitoring, backup/restore and a supported .NET runtime. Rehearse the identity cutover and rollback compatibility. No SSH transfer, HTTPS smoke, real Telegram delivery, production migration or deployment has been performed. Full action-source/supply-chain trust and hosted runner differences are not established by YAML lint alone.
