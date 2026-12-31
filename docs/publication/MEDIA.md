# Publication media provenance

`MEDIA_PROVENANCE.json` is a per-file SHA-256 inventory, not a blanket license or ownership certificate. The exporter refuses approved media whose bytes change without rereview.

- `frontend/public/icons/ui/*.svg`: 25 original geometric drawings authored for Phase 5.1. No third-party icon paths, fonts, bank logos or operating-system logos were copied. Payment choices retain their existing text labels and use a generic card symbol; social links use generic message/camera symbols without claiming endorsement.
- `hardora-mark.svg` and `hardora-placeholder.svg`: native HARDORA mark and neutral product placeholder. The latter explicitly says “Image unavailable”; it never claims to photograph a real product.
- `hardora-studio.png`: the original conceptual HARDORA illustration introduced in Phase 4B. It is identified as conceptual artwork rather than a photograph of an actual catalog SKU.
- `docs/screenshots/*.png`: deterministic synthetic documentation captures. Earlier Phase 5 captures used original geometric icon substitutions. Refreshed Phase 5.1 captures use the candidate's actual approved assets and explicit demo notice.
- Publication visual expectations, when listed in the inventory, are captured from the sanitized synthetic candidate in a separate namespace. They contain no customer media, original runtime uploads or operational credentials.

All unapproved legacy product/review photos, raster icons, fonts and runtime uploads are excluded. Controlled OFL test fonts are a separately recorded exception below. No old upload is restored to make a build pass. Real API product media are preserved in private databases and remain subject to their own rights/privacy decisions. Missing or unavailable media render a labeled neutral fallback; product names, prices, selections and order data are not rewritten by that rendering behavior.

The public export enables a visible portfolio/demo notice in both SPAs and replaces historical reviews with explicitly synthetic records without photos. Fresh development seed products are named HARDORA Demo; seeding never updates an existing catalog. There is no payment gateway and no claim of real orders/customers in this demonstration.

System fonts require no bundled third-party font redistribution. The Font Awesome CDN dependency was removed; all symbols needed by the public application are self-contained.

**Owner approval remains required:** establish ownership/contributor permissions and choose the source/media distribution license before publication. This provenance record does not grant rights over excluded assets or imply operational credential rotation.


## Canonical test font and screenshot inputs

The inventory now contains 131 original/conceptual/synthetic/font-license inputs: 79 initial media entries preserved unchanged, 44 separately reviewed canonical PNGs and eight Noto font/license files. No screenshot is regenerated during release preparation. All PNG metadata are inspected without printing payload values; original customer media/uploads remain excluded.

`frontend/tests/visual/fonts/` contains Noto Sans, Noto Sans Symbols, Noto Sans Symbols 2 and Noto Sans Math. Each directory includes the corresponding OFL-1.1 copyright/license. Binary hashes, exact Google Fonts revisions/URLs, upstream notice hashes and whitespace-only notice normalization are in `frontend/tests/visual/environment.json`. Font binaries are unmodified. Noto Color Emoji comes from the digest-pinned test image with its package notice, not a repository copy. No proprietary Windows fonts are copied.

These fonts are test inputs, not imported into either SPA or deployed as application font assets. Their included OFL permits distribution subject to its terms; it does not license unrelated source/brand/artwork. Source, HARDORA artwork and synthetic screenshot distribution still require owner approval. [Explicit A/B/C decision](LICENSING_DECISION.md).
