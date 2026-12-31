# Source and media distribution decision

**Current status: BLOCKED — OWNER ACTION. Keep HARDORA private.** No root source license is added or inferred. A provenance description is evidence of origin, not a certificate of ownership or permission.

| Option | Consequences and prerequisites | Decision |
| --- | --- | --- |
| A — Public source without an open-source license | Owner first confirms all distribution rights. Default copyright restrictions remain; this is source-visible, not an open-source grant. GitHub public viewing/forking terms still apply. | Unselected |
| B — Public with a selected open-source license | Confirm all source/contributor/media rights and compatibility first; owner explicitly chooses terms. Add the approved license and required notices in a separate reviewed change. | Unselected |
| C — Keep private until ownership is confirmed | Current required posture; complete source/media/third-party review without releasing or changing visibility. | Recommended interim posture; no final owner rights approval claimed |

GitHub explains the distinction in [Licensing a repository](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/licensing-a-repository). This document is release engineering guidance, not a legal opinion or invented rights grant.

## Provenance groups

| Material | Evidence | Distribution conclusion |
| --- | --- | --- |
| Application code and HARDORA brand | Sanitized source, recorded authored/refactoring history; original private ancestry deliberately excluded | Authorship/contributor permissions need owner confirmation; no blanket license |
| SVG marks/icons/placeholder | Per-file digests and authored geometric artwork recorded in MEDIA.md | Owner approves distribution terms; no copied commercial icon library assumed |
| Conceptual HARDORA illustration | Identified conceptual artwork, not a catalog/customer photograph | Owner confirms generation/source rights and selected terms |
| Screenshots/reviews/demo data | Actual application captures with synthetic labeled fixtures, no original customer uploads | Underlying source/media rights and screenshots' distribution still need owner approval |
| Four bundled Noto test font families | Exact Google Fonts revisions/hashes; unmodified binaries and OFL-1.1 copyright/license files alongside each family | Redistributable under those included OFL terms; do not relicense them as application source |
| Pinned image Noto Color Emoji | OFL package copyright in the digest-pinned test image; not copied into the repository/application bundle | Container dependency retains its own terms; not a bundled proprietary Windows font |
| Third-party libraries/tools | Lockfiles, package metadata and upstream licenses | Separate terms apply; inventory is not blanket legal approval |
| Legacy photos/fonts/icons/runtime uploads/private databases/history | Excluded from sanitized source; no import permitted | Uncertain/private material remains excluded; no approval inferred |

Owner record required: selected option, reviewed scope, author/contributor permissions, asset/license exceptions, selected license if any, date and approver. Keep private sensitive rights evidence outside the public source. [Media provenance](MEDIA.md), [notices](THIRD_PARTY_NOTICES.md), [owner checklist](OWNER_ACTION_CHECKLIST.md).
