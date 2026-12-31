# Contributing

Use the isolated demo and disposable test database described in the README. Do not use production credentials, customer records or private media. Keep business changes focused; preserve routes, price semantics, PATCH omission/null handling, inventory/idempotency and both themes unless the change explicitly requires a compatible correction.

Use the stable .NET 10 SDK selected by `global.json`, current 10.0 runtime patches, Node 24 and PostgreSQL 16. Publication media must be original or rights-cleared and listed with its current digest in `docs/publication/MEDIA_PROVENANCE.json`; an unreviewed image is not a build workaround. Run `node scripts/check-public-media.mjs` with frontend gates. A source-only export is checked independently of the private development tree.

Run backend tests with `COMPZONA_TEST_POSTGRES` set to a disposable loopback database named `compzona_test`. Run frontend units, lint/types, browser fixtures and real API journeys with the separate `compzona_live_test` database. Never count skipped integration tests as passes. Canonical visuals require the [digest-pinned Linux/Chromium/font environment](frontend/tests/visual/README.md); historical Windows/Edge expectations remain separate. Do not refresh images or increase thresholds merely to hide a regression.

Release metadata must agree across the API and both private SPA manifests/lock roots. Preserve dependency graphs unless a separate reviewed update justifies a change. Publication packages exclude debug symbols/source maps and record version, revision, exact committed-source manifest and checksums. Owner-only rotation, rights, settings and release decisions remain in the [final checklist](docs/publication/FINAL_RELEASE_CHECKLIST.md).

Describe behavior and validation in pull requests. Include reviewed additive migrations and a recovery plan for persistence changes. Keep credentials out of code, artifacts, screenshots and logs. Review media rights before adding assets. The owner has not yet approved a repository-wide source license; do not imply unrestricted redistribution rights for third-party material.
