# Public source release gates

**The original repository must remain private.** The Phase 5.1 candidate is a separately tested source export; it is not owner-approved for publication. Do not mirror/push old history, copy `.git`, rewrite the original ancestry or fabricate historical commits.

## Implemented and locally verifiable

- Deterministic exporter selects tracked/unignored regular current files, rejects private/generated paths and symlinks, excludes unknown-rights media and old private evidence, writes per-file digests and a snapshot fingerprint. Media must match `MEDIA_PROVENANCE.json`. Export-only transforms replace historical reviews with explicit synthetic records, enable the visible portfolio notice in both SPAs and turn excluded private-history links into notes; every transform is recorded.
- Candidate has no original Git metadata, ignored credentials/data/logs or build outputs. No repository is initialized by the exporter.
- Current source and proposed candidate receive separate secret/artifact scans. Original history is scanned only as private exposure evidence; no live credential validity check is performed.
- Independent validation rejected an earlier draft containing four tracked `.bin` uploads. The corrected exporter excludes all runtime uploads and unapproved binary content. The source hygiene gate now intentionally flags all 78 tracked upload paths in the private tree; no original data were deleted. Only the new validated export is a candidate for further owner review, and earlier drafts must stay private.
- Phase 5.1 replaces unknown-rights UI assets with 25 original lightweight SVG symbols, repairs seed/SEO image references, removes the external icon-font dependency and serves shared approved assets from the admin base path. A labeled neutral fallback handles unavailable product images without changing stored URLs. Static media checks pass and both sanitized preview builds succeed; the former `settings-sliders.png` build blocker is repaired.
- Seven refreshed documentation screenshots use synthetic data and actual approved application assets, with no DOM icon substitutions. Forty-four publication visual expectations use a separate namespace; all historic private image sets remain untouched and are excluded. [Media provenance](MEDIA.md) records originals/conceptual art/synthetic captures; it does not grant a blanket license.
- The runtime is upgraded to .NET/ASP.NET Core/EF Core 10 LTS with Npgsql EF 10.0.4; SDK 10.0.405 and runtime 10.0.16 are the current minimums. EF reports no schema change and historical migrations/snapshot are unchanged. Real PostgreSQL/security/commerce regression results are separated between private source and candidate in [Phase 5.1](../refactoring/PHASE_5_1_PUBLICATION_REMEDIATION.md).

## Owner actions — public release blocked until resolved

| Gate | Required evidence |
| --- | --- |
| Operational exposure | Confirm database/admin credential and JWT-key rotation, revoke/replace affected Telegram bots, review SMTP/API/cloud credentials and private logs/backups where applicable. Never paste replacement secrets into issues/reports. |
| Source license | Establish ownership/contributor permissions and select an appropriate source license. No blanket LICENSE was invented during this task. |
| Original media / demonstration | Approve ownership and distribution terms for the per-file original/conceptual/synthetic inventory. Excluded legacy photos/fonts/icons/uploads are not needed by the candidate and must stay excluded unless separately cleared. Both SPAs label fictional portfolio content; do not present demonstration products/reviews/marketing terms as production evidence. |
| Runtime servicing | Keep .NET/ASP.NET Core 10 patches current, including actual deployment hosts. The source upgrade and task-local SDK do not patch a VPS; a clean vulnerability feed is not a host inventory. |
| Exact candidate | Freeze the approved manifest, scan recursively with Gitleaks plus structured/private-path checks, inspect screenshots/metadata and all remaining binaries. Heuristics do not establish absence of all possible secrets/PII. |
| Reproducibility | Approve the exact final manifest and inspect the independent candidate results, not private-tree totals. Reverify after any source/media change. Install/build/test in a separate copy so the frozen source export remains free of dependencies, artifacts, logs and database files. |
| GitHub controls | Enable private reporting, branch protection, least-privilege Actions and production environment rules. Observe actual hosted CI/CodeQL on the fresh repository; no hosted result is claimed locally. |

### Create a fresh history only after approval

The exporter identifies the exact reviewed worktree via file digests/fingerprint, including uncommitted implementation changes. Re-export to a new empty directory after any approved change; never overwrite the original repository or silently mutate an already reviewed snapshot. Compare manifests and rescan.

After the owner approves that exact complete candidate, the owner may run these commands **in the candidate directory**:

```sh
git init --initial-branch=main
git add .
git commit -m "Initial reviewed HARDORA source"
```

These commands were not executed. Choose the destination/name/access policy separately; no public repository, remote, commit or push is created by this task. Never use `git push --mirror` or import old refs/tags/stashes. A single honest initial commit is preferable to invented development history.

## Media/provenance record

`frontend/public/images/hardora-studio.png` is the original conceptual illustration documented in Phase 4B, not a catalog SKU. The HARDORA mark/placeholder are native authored SVGs. Legacy raster media are not assumed redistributable merely because they exist in Git. Source ownership and final license approval remain with the owner. Actual production media were not silently replaced.

Phase 5.1 captures use the actual new SVGs instead of the earlier screenshot-only substitutions. See [MEDIA.md](MEDIA.md) and its exact digest inventory. No real catalog data or private upload was substituted or deleted.

## Credential rotation / revocation checklist — owner execution only

- Rotate exposed PostgreSQL/admin credentials and JWT signing keys; revoke affected sessions and remove obsolete configuration copies from active hosts using a reviewed operational plan.
- Replace/revoke affected Telegram bot credentials and verify destinations privately. Review SMTP/API/cloud/deployment credentials where applicable.
- Review private logs, backups, build/publish copies and access records; retain evidence privately. Current-source removal and a fresh Git history do not revoke an exposed credential.
- Confirm completion through an appropriate private operational record. Never paste old/replacement values into reports, issues, commits or chat. **This task performs no live credential rotation.**

## Hosted verification still required

Observe actual GitHub Verification/CodeQL and Windows visual workflow results on the fresh approved source. Configure branch protection, private vulnerability reporting and least-privilege Actions. Configure and test required-reviewer/self-review prevention and main-only production environments, SSH host verification/minimum-scope credentials, current runtimes, TLS/proxy behavior, backup/restore and synthetic staging smoke tests. No hosted success, deployment or production migration is claimed locally.

Exact local private/candidate gates and the final manifest location are recorded in [Phase 5.1](../refactoring/PHASE_5_1_PUBLICATION_REMEDIATION.md). **Implemented but not hosted/deployed:** workflows/runbooks. **Remaining risk:** original exposed ancestry, owner rotation/license decisions and platform/operational gaps. **Readiness to create a public repository:** only after exact-candidate local checks pass and the remaining owner gates are approved; no repository is initialized by these tools.
