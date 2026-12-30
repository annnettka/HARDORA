# Security reporting

Do not disclose exploitable details, credentials, customer data or private logs in public issues. When the approved public repository exists, use GitHub private vulnerability reporting if enabled. Until an owner establishes that channel, contact the repository owner through an already trusted private channel; no operational security mailbox is claimed here.

Provide the affected revision, minimal reproduction using synthetic data, impact and a proposed fix where possible. No response-time commitment, certification or bug-bounty program is implied.

The private repository's original history contains exposed credentials. Keep it private, rotate affected operational credentials and publish only a separately reviewed clean export. Current source targets .NET 10 LTS with .NET/ASP.NET Core runtime 10.0.16 minimum; maintain current servicing patches on actual hosts. No live rotation, hosted CI result or production verification is implied by the source upgrade. See [Phase 5.1 evidence](docs/refactoring/PHASE_5_1_PUBLICATION_REMEDIATION.md), [the historical Phase 5 security record](docs/security/PHASE_5_SECURITY_AUDIT.md) and [release gates](docs/publication/PUBLIC_RELEASE_CHECKLIST.md).
