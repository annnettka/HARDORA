# Security reporting

Do not disclose exploitable details, credentials, customer data or private logs in public issues. When the approved public repository exists, use GitHub private vulnerability reporting if enabled. Until an owner establishes that channel, contact the repository owner through an already trusted private channel; no operational security mailbox is claimed here.

Provide the affected revision, minimal reproduction using synthetic data, impact and a proposed fix where possible. No response-time commitment, certification or bug-bounty program is implied.

The original private CompZona history contained exposed credentials and must remain excluded. This HARDORA repository has a separate sanitized initial root; never import or mirror the old ancestry/uploads. Current clean-source/history scans do not establish that historical operational credentials were revoked. The owner must independently complete the [rotation checklist](docs/publication/OWNER_ACTION_CHECKLIST.md).

Current source targets .NET 10 LTS with .NET/ASP.NET Core runtime 10.0.16 minimum; maintain servicing patches on actual hosts. Exact-candidate hosted results, bounded Semgrep/Roslyn scope and unverified production controls belong to the [release attestation](docs/publication/RELEASE_SECURITY_ATTESTATION.md). Native private CodeQL remains unavailable under the current entitlement. No scan implies ownership approval, credential rotation or production certification. Publication remains blocked by the [final release gates](docs/publication/FINAL_RELEASE_CHECKLIST.md); the repository stays private until a separate explicit owner decision.
