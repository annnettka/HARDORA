# GitHub release controls — observed state and owner setup

Repository review: `annnettka/HARDORA`, private personal Free account. Baseline main is `1a77a0115069166238696c3f9f933f9ed78b93e1`; PR #19/#20 are merged. API inspection found main `protected: false`; branch protection and rulesets return HTTP 403 requiring a supported plan for this private repository. No settings or plan purchase is performed here.

| Control | Observed state | Gate |
| --- | --- | --- |
| Visibility | Private | PASS; preserve |
| Default Actions token | Read; PR approval disabled | PASS |
| Source action pins | Existing external actions use explicit commit SHAs | PASS in workflow lint/review; not a full supply-chain audit |
| Actions account policy | All actions allowed; SHA-pin enforcement disabled | BLOCKED — OWNER ACTION review restriction policy |
| Main protection/rulesets | Not enforced; HTTP 403 on private Free | BLOCKED — OWNER ACTION |
| Environments | No staging/production environments configured | BLOCKED — OWNER ACTION before any deployment |
| Dependency update PRs | 18 open Dependabot PRs, weekly configuration | PASS availability; updates require review |
| Dependabot alerts | API reports disabled, HTTP 403 | BLOCKED — OWNER ACTION enable if available; audits are separate |
| Native CodeQL | HTTP 403; capability workflow fails honestly | NOT APPLICABLE as a required PR check under current entitlement; capability remains blocked |
| Private vulnerability reporting | Endpoint HTTP 404; not confirmed available/configured | NOT VERIFIED; owner checks eligibility if separately publishing |

Protected-branch availability is documented by [GitHub](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches). Do not make the repository public or buy features to bypass this task's limits. Manual review is a temporary operational practice, not enforced protection.

## Proposed main rule (owner applies when eligible)

Settings → Rules → Rulesets (or Branches → protection) → target `main`: require a pull request; require successful checks and up-to-date integration; require conversation resolution; disallow force pushes and deletion; restrict bypass, including administrative bypass. Request one independent approving review when an eligible reviewer exists; the author cannot self-approve. A solo-maintainer exception must be an explicit recorded owner risk decision, never misreported as independent review.

The actual observed GitHub check-run names are **`backend`, `frontend`, `security`, `sast`, `visual / canonical`**. Select their GitHub Actions app contexts after the release PR completes. These check names were read from the API, not invented labels. Keep them unique across workflows.

Do not require `package` on PRs (intentionally conditional), `visual / windows` (historical diagnostic), `availability`/`analyze` (unavailable CodeQL), or the automated `Dependabot` task as a substitute for verification. Manual Verification and push-to-main separately exercise packaging.

## Environments and policy

Settings → Environments: prepare `staging` and `production`, allow only main deployments, configure required independent reviewers and self-review prevention where entitlement permits, review bypass rights and add only minimum-scope environment secrets. Protect branch/admin access before adding real credentials. The unchanged delivery preflight rejects production without actual reviewer rules; no environment approval is simulated.

Settings → Actions → General: retain read-only default permissions and disabled Actions PR approvals; consider an explicit allowed-actions policy and SHA enforcement. Review third-party action source/runner access. Settings → security/dependency settings: enable dependency graph/alerts where available and retain weekly Dependabot, official audits and redacted Gitleaks. Do not silently remove the blocked CodeQL workflow to make the Actions page green.

Semgrep CE is local-rule syntactic analysis of JS/TS/Vue scripts plus one raw-template directive policy; Roslyn checks supported .NET API patterns. Neither supplies complete cross-function taint analysis or CodeQL parity. Secret scans do not rotate historical credentials.
