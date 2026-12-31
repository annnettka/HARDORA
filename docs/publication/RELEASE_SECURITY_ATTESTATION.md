# Release security attestation — v1.0.0 candidate

This is a scoped engineering evidence record, not a signed legal attestation or proof of complete security. **Publication approval: withheld; owner gates unresolved.** Exact final candidate results are bound to its release PR, generated SOURCE_MANIFEST.json and final readiness report. Until those completed checks are observed, candidate gates are NOT VERIFIED; old reports do not transfer a pass.

## Evidence identity and scope

Baseline main: `1a77a0115069166238696c3f9f933f9ed78b93e1`. Initial sanitized root: `b4682ebd7cd173dfa7d7978052c1fdd49ae2c334`. Phase 5.2 and Phase 5.3 are present as reviewed squash merges. No original CompZona ancestry/uploads/database is imported. PUBLICATION_MANIFEST.json stays immutable for the initial export. Current release manifests are generated from exact committed Git blobs; they include candidate version, source SHA, every tracked file's bytes/hash and a deterministic snapshot fingerprint without self-reference or ignored data.

## Controls tested for each candidate

| Control | Evidence and practical limit |
| --- | --- |
| Current source/history Gitleaks | Redacted scans of all proposed history/current source; heuristic coverage, not secret revocation |
| Structured hygiene/configuration | Reject private paths/populated runtime settings; no original uploads, databases, private keys or generated build trees in source |
| Identity/JWT/authz | Actual HTTP/PostgreSQL regressions for provisioning, lockout, signatures/claims, session revocation and account/role safeguards; not MFA or production access review |
| Commerce/concurrency | Real disposable PostgreSQL regressions and browser/API journeys; not proof of every workload or production isolation setting |
| Semgrep CE | Pinned offline local-rule JS/TS/Vue-script policies, raw-template directive rule, exact inventory and real positive/negative controls; not complete taint/CodeQL coverage |
| Roslyn | Security/All compiler build and actual unsafe/safe token-randomness controls; exploratory unsupported XML detection is not claimed |
| Dependency/workflow checks | Official npm/NuGet audits, actionlint/ShellCheck and explicit action pins; feeds/time limited, not every third-party supply-chain audit |
| Visual/media | Exact canonical environment, no image updates, all historical/current hashes, metadata review and licensed test-font notices; not ownership approval or universal accessibility |
| Publication package | Reject private/source/debug/map files and populated secrets; inspect version, revision, source manifest, archive paths and all content checksums; never execute/deploy downloaded package |

Baseline archive review freshly found `api/CompZona.Api.pdb`; release publishing now disables debug symbols and the real package checker rejects PDB/maps/source files. Five new isolated hygiene tests exercise clean acceptance and deliberate debug/configuration failures. Historical migrations, commerce behavior, UI and canonical images are unchanged.

## Controls not established

- Historical operational credential rotation: **BLOCKED — OWNER ACTION**, not performed or tested using old live secrets.
- Source/media ownership/distribution approval and license choice: **BLOCKED — OWNER ACTION**; no root license added.
- Main enforcement: **BLOCKED — OWNER ACTION**; private Free branch/ruleset APIs return 403 and main is unprotected.
- Native private CodeQL: **BLOCKED entitlement / NOT APPLICABLE as required PR context**, no successful native scan/SARIF claimed.
- Staging/production TLS, proxy trust, operator access, backup/restore, monitoring, real Telegram delivery and operational recovery: **NOT VERIFIED**. No environment/production secrets are provisioned or deployment executed.
- Penetration testing, full taint coverage, real-world fraud/payment handling, full browser/accessibility certification and production performance: **NOT VERIFIED / outside portfolio claims**.

Default Actions token is read-only with PR approvals disabled. Actions-wide allowlisting/SHA enforcement, dependency alerts, environment protection and private reporting eligibility remain owner configuration decisions. Required checks must use observed successful PR names, not conditionally skipped jobs. [GitHub controls](GITHUB_RELEASE_CONTROLS.md).

No scanning result establishes absence of every secret, vulnerability or personal identifier. Record fresh completed exact-head results before merging/tagging; preserve private evidence without credential values. [Owner checklist](OWNER_ACTION_CHECKLIST.md), [final release gates](FINAL_RELEASE_CHECKLIST.md).
