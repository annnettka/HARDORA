# Final v1.0.0 release checklist

**Publication verdict: NO-GO — mandatory owner actions remain.** Engineering preparation and private PR verification do not authorize publication, tagging, deployment or changing visibility.

Statuses: PASS; FAIL; BLOCKED — OWNER ACTION; NOT VERIFIED; NOT APPLICABLE. PASS means evidence for the exact candidate, not an unconditional production guarantee.

| Gate | Status at preparation | Required evidence |
| --- | --- | --- |
| Main includes Phase 5.2/5.3; clean sanitized root | PASS baseline inspection | Current main 1a77a0115069166238696c3f9f933f9ed78b93e1; initial root b4682ebd7cd173dfa7d7978052c1fdd49ae2c334 |
| Candidate source/version/manifest | PASS for tested implementation a45341b; repeat final-head checks | SHA-bound manifests verify all 582 source files; API and both SPAs/locks 1.0.0 |
| Full hosted Verification + manual package | PASS for tested implementation a45341b; final PR checks govern final head | Completed exact-head runs/independent artifacts in RELEASE_SECURITY_ATTESTATION.md |
| Current source/history redacted scanning and media | PASS for tested implementation; recheck final head | Gitleaks, structured hygiene, all 96 PNGs without text/EXIF chunks, 131 media hashes preserved |
| Debug/source-map-free package | PASS for inspected a45341b archive; repeat for approved main | No PDB/maps/source/private fields/directives; all 104 content hashes, version/revision/source manifest agree |
| Native private CodeQL required check | NOT APPLICABLE under current entitlement | Capability remains blocked honestly; bounded SAST preserved |
| Credential rotation/revocation | BLOCKED — OWNER ACTION | Independent private confirmation; no secret values |
| Source/media ownership and distribution terms | BLOCKED — OWNER ACTION | Signed-off scope and A/B/C decision; no inferred license |
| Third-party redistribution obligations | BLOCKED — OWNER ACTION review | Package/license inventory plus retained required notices; no blanket certificate |
| Main protection and bypass review | BLOCKED — OWNER ACTION | Current private Free protection unavailable; explicit supported control/owner risk decision |
| Dependency alerts/Actions policy | BLOCKED — OWNER ACTION | Alerts disabled; policy reviewed; scans are not account settings |
| Production deployment/environment/HTTPS/recovery | NOT VERIFIED | Not a deployment release; real staging/TLS/proxy/backup/restore/monitoring remain separate prerequisites |
| v1.0.0 tag/GitHub Release/public visibility | BLOCKED — OWNER ACTION | Separate explicit approvals after exact main checks and all mandatory gates |

The final readiness report and release PR record the actual observed candidate SHA, changed files and results. Replace NOT VERIFIED with PASS only for evidence actually completed; never infer revocation/rights/settings from a green workflow. A remaining mandatory owner gate keeps publication NO-GO.

## Owner-executed release sequence

1. Review release-preparation PR, notes, complete diff and independent evidence.
2. Merge only after approval; this task does not merge.
3. Observe successful Verification on the resulting main SHA, including package; inspect artifacts/checksums and preserve them beyond seven-day CI retention.
4. Independently confirm historical credential rotation/revocation.
5. Confirm source/media distribution rights, selected terms and third-party notices.
6. Confirm branch/settings/bypass/environment decisions and required successful contexts.
7. Confirm version 1.0.0, exact main SHA, release notes and approved artifacts/manifests.
8. Obtain explicit owner release approval.
9. Only then create an annotated v1.0.0 tag pointing at that verified main SHA.
10. Create the GitHub Release with approved source/binary artifacts, notes, provenance and checksums.
11. Change visibility to Public only after a separate explicit owner decision.

Steps 8–11 are not performed by this task. Production deployment is not implied by any step. No force push/mirror/import of the original private repository is appropriate.
