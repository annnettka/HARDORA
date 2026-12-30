# Publication media provenance

`MEDIA_PROVENANCE.json` is a per-file SHA-256 inventory, not a blanket license or ownership certificate. The exporter refuses approved media whose bytes change without rereview.

- `frontend/public/icons/ui/*.svg`: 25 original geometric drawings authored for Phase 5.1. No third-party icon paths, fonts, bank logos or operating-system logos were copied. Payment choices retain their existing text labels and use a generic card symbol; social links use generic message/camera symbols without claiming endorsement.
- `hardora-mark.svg` and `hardora-placeholder.svg`: native HARDORA mark and neutral product placeholder. The latter explicitly says “Image unavailable”; it never claims to photograph a real product.
- `hardora-studio.png`: the original conceptual HARDORA illustration introduced in Phase 4B. It is identified as conceptual artwork rather than a photograph of an actual catalog SKU.
- `docs/screenshots/*.png`: deterministic synthetic documentation captures. Earlier Phase 5 captures used original geometric icon substitutions. Refreshed Phase 5.1 captures use the candidate's actual approved assets and explicit demo notice.
- Publication visual expectations, when listed in the inventory, are captured from the sanitized synthetic candidate in a separate namespace. They contain no customer media, original runtime uploads or operational credentials.

All legacy product/review photos, raster icons, fonts and runtime uploads are excluded. No old upload is restored to make a build pass. Real API product media are preserved in private databases and remain subject to their own rights/privacy decisions. Missing or unavailable media render a labeled neutral fallback; product names, prices, selections and order data are not rewritten by that rendering behavior.

The public export enables a visible portfolio/demo notice in both SPAs and replaces historical reviews with explicitly synthetic records without photos. Fresh development seed products are named HARDORA Demo; seeding never updates an existing catalog. There is no payment gateway and no claim of real orders/customers in this demonstration.

System fonts require no bundled third-party font redistribution. The Font Awesome CDN dependency was removed; all symbols needed by the public application are self-contained.

**Owner approval remains required:** establish ownership/contributor permissions and choose the source/media distribution license before publication. This provenance record does not grant rights over excluded assets or imply operational credential rotation.
