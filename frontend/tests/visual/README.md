# Canonical visual inputs

The owner selected a reproducible Linux/Chromium target in Phase 5.3. `environment.json` pins the official Playwright 1.58.2 Ubuntu Noble image by registry digest, Chromium 145.0.7632.6 and font/license bytes by SHA-256. Font binaries are unmodified; OFL files retain their original wording/copyright with trailing whitespace normalized, recorded alongside upstream hashes. The container architecture is Linux/amd64. `fonts.conf` discovers only the supplied Noto families; no Windows font is copied or required.

Noto Sans, the two Noto Sans Symbols families and Noto Sans Math come from the exact Google Fonts commits/URLs recorded in `environment.json`. Each font directory retains its copyright notice and SIL Open Font License 1.1. Color emoji uses the unmodified OFL Noto Color Emoji font already in the digest-pinned Ubuntu image; its package copyright notice and hash are recorded. These are test inputs, outside public application assets, and are not imported by either SPA. Their OFL redistribution permission does not grant a license to unrelated project source/media.

The same 44 light/dark desktop/mobile/admin scenarios use `hardora-canonical-v1`, separately from the historical Windows namespace. Normal comparison sets `updateSnapshots: none` and zero different pixels. Recording requires an explicit manual workflow input and produces review artifacts; recording is not a comparison result. Review the image set before importing it. The historical files and `npm run test:visual` remain available for the old Windows target.

The canonical fixture asserts DPR 1, visual scale 1, actual/configured viewport equality, reduced motion, loaded fonts, loaded painted images, no asset failures and no running animations. Finite animations finish and infinite ones pause at their initial frame, matching the existing disabled-animation capture policy; readiness waits for browser settlement. Transparent hover/off-canvas images are distinguished by actual visibility, covered by browser regression controls. Fontconfig charsets must cover every visible UI text character so missing-glyph boxes cannot silently become expectations. Existing deterministic API fixtures, fixed date and locale/timezone remain. Motion uses supported context options/explicit emulation; Playwright 1.58.2 ignores the old top-level test `reducedMotion` field. Per-case diagnostics contain font usage/metrics and capture readiness; environment diagnostics contain OS/browser/font fingerprints. No application CSS or product data is modified.

Run the **Canonical visual comparisons** workflow with target `canonical` and record `false`, or let Verification call it. To record an intentionally reviewed new target use record `true`; never use that mode as release verification. For the historical diagnostic use target `windows`, record `false`. Local comparisons must run inside the exact pinned Linux container and supply `FONTCONFIG_FILE` and `HARDORA_VISUAL_IMAGE`; the setup fails closed on unsupported host/tool/font drift.

For a committed source-only checkout, run this in Bash with Docker already available. It streams only tracked `HEAD` files into an ephemeral container; it neither mounts the working tree nor replaces host dependencies. On Windows use a binary-safe Bash pipeline rather than legacy Windows PowerShell's text pipeline.

```bash
image="$(node -p "require('./frontend/tests/visual/environment.json').image")"
git archive HEAD | docker run --rm -i --platform linux/amd64 --ipc=host \
  -e HARDORA_VISUAL_IMAGE="$image" \
  -e FONTCONFIG_FILE=/work/frontend/tests/visual/fonts.conf \
  -w /work "$image" bash -e -o pipefail -c '
    tar -xf - -C /work
    npm --prefix frontend ci
    npm --prefix frontend/admin ci
    python3 scripts/check-canonical-assets.py
    npm --prefix frontend run test:visual:canonical -- --update-snapshots=none
  '
```

Inspect screenshot/environment artifacts through Actions for retained diagnostics. A normal comparison never generates new expectations. Review all changed images, update their ledger/media hashes and retain the old namespace when deliberately adopting a different rendering target.
