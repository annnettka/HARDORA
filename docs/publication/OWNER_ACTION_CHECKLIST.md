# Owner action checklist — release remains blocked

No box is pre-approved. Record completion privately using dates, actors, affected systems and revocation verification; never record old/replacement values, password hashes, JWTs or bot tokens in this repository, PRs or chat. Clean scans remove exposure from a candidate; they do not revoke an exposed credential. This task rotates no real credential.

## Historical credential rotation / revocation

| Status | Owner action | Safe evidence |
| --- | --- | --- |
| BLOCKED — OWNER ACTION | Inventory every operational system that used original private credentials, including copies/configuration/backups | Private asset register, no values |
| BLOCKED — OWNER ACTION | Rotate affected PostgreSQL users/passwords, audit grants and application connections | New access verified, old access revoked, timestamp |
| BLOCKED — OWNER ACTION | Rotate exposed administrator passwords/configuration hashes; import/cut over reviewed Identity accounts and invalidate old sessions | Authorized login succeeds; prior sessions/credentials fail |
| BLOCKED — OWNER ACTION | Replace JWT signing keys on all instances, review issuer/audience and revoke old sessions | Old token rejection and synchronized rollout record |
| BLOCKED — OWNER ACTION | Revoke/replace affected order/support Telegram bot credentials; privately verify intended destinations | Bot-provider revocation and authorized synthetic delivery record |
| BLOCKED — OWNER ACTION | Review SMTP/API/cloud/OAuth/GitHub/deployment/SSH credentials if used or exposed | Provider revocation/access review, otherwise explicit not-applicable decision |
| BLOCKED — OWNER ACTION | Remove obsolete operational copies from active hosts through a reviewed plan; secure retained forensic history/logs/backups | Private retention/access decision; do not rewrite the original repository |
| BLOCKED — OWNER ACTION | Review access/audit logs for misuse and required notifications | Private incident assessment |
| BLOCKED — OWNER ACTION | Independently attest rotation completeness | Owner identity/date and private record reference |

Test/demo random credentials generated under ignored scratch directories are separate from real operational identities. Do not reuse them in production. Do not test old secrets against live systems without the owner's explicit operational process.

## Rights, repository and release decisions

- [ ] Confirm source authorship/contributor permissions and original HARDORA asset distribution rights.
- [ ] Choose A/B/C in [licensing decision](LICENSING_DECISION.md); select an actual license only after approval.
- [ ] Review upstream dependency redistribution terms and retain required notices.
- [ ] Address unavailable private branch protection; do not change visibility merely to bypass plan limits.
- [ ] Review Actions policy, dependency alerts and deployment environment restrictions.
- [ ] Review the release PR and exact candidate SHA, manifests, screenshots and completed hosted runs.
- [ ] Merge only after review, then independently verify the resulting main SHA and package.
- [ ] Confirm v1.0.0 notes, rights, rotations and settings before requesting release approval.
- [ ] Separate explicit decisions for annotated tag, GitHub Release, approved artifacts and eventual visibility.

These checkboxes are owner-executed gates, not a request to publish or a claim of approval. See [final checklist](FINAL_RELEASE_CHECKLIST.md).
