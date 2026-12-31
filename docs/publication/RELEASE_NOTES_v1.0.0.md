# HARDORA v1.0.0 — Initial Portfolio Release

**DRAFT — release candidate, not published.** No tag, GitHub Release, visibility change or deployment has been performed. Public release remains NO-GO until mandatory owner gates are satisfied.

HARDORA is a Ukrainian electronics-commerce demonstration built with ASP.NET Core 10, PostgreSQL/EF Core and Vue 3. It demonstrates engineering workflows with synthetic data, not a live store or evidence of commercial adoption.

## Included functionality

- Catalog systems/components/peripherals, filtered paging, subtype details, galleries and labeled unavailable-image fallback.
- Local favorites/comparison, guest cart, backend-authoritative prices/quotes and transactional/idempotent checkout with stock protection.
- Lazy/restorable PC configurator and validated atomic cart submission; estimates remain advisory.
- Persistent administrator Identity, explicit provisioning, owner safeguards, lockout, bounded JWT sessions and server revocation.
- Versioned product/order editing, supported order transitions, bounded Excel interchange and controlled uploads.
- Optional durable Telegram notifications and coordinated incoming polling/checkpoints; disabled in isolated demo.
- Preserved light/dark storefront/admin presentation and explicit demo contacts/reviews.

## Architecture and security

One modular ASP.NET Core monolith and database, two independently built feature-oriented SPAs, shared browser contracts and deliberate PostgreSQL transaction/locking boundaries. Historical migrations and compatible commerce contracts are preserved. Effective price remains `SalePrice ?? Price`; no payment provider is connected.

SHA-pinned Actions run real disposable PostgreSQL tests, units, fixtures, production-build API journeys, canonical Linux/Chromium comparisons, Semgrep/Roslyn controls, redacted source/history Gitleaks, dependency audits, workflow lint and source/media/archive gates. New release packaging excludes debug/source-map files and records VERSION, REVISION, SOURCE_MANIFEST.json and SHA256SUMS. The initial PUBLICATION_MANIFEST remains historical provenance, not today's source checksum list.

Exact counts/results belong to the completed release PR and its SHA-bound manifests/artifacts, never an assumed historical report. Native private CodeQL remains blocked by entitlement and is not claimed passed. [Security attestation](RELEASE_SECURITY_ATTESTATION.md).

## Installation and demo

Use Node.js 24/npm, Python 3, .NET SDK 10.0.405/newer stable 10.0 feature band with runtime 10.0.16/newer 10.0 patch, and PostgreSQL 16 binaries. Run `npm --prefix frontend ci`, `npm --prefix frontend/admin ci`, `dotnet tool restore`, then `npm --prefix frontend run dev:stack`. Windows may use `npm.cmd`; configure HARDORA_PG_BIN if required.

The launcher creates an isolated loopback database, explicitly provisions random synthetic credentials in ignored scratch storage and starts storefront/admin/API. No default production admin exists. The exact commands, URLs, environment variables and migration/testing instructions are in the [README](../../README.md). Parts/peripherals start empty; create synthetic examples through the admin. No real payment or Telegram access is needed.

## Known limitations and owner gates

No payment gateway/MFA, production-scale benchmark, full accessibility certification or real operational validation. Rate limits are process-local; uploads have signature-only validation; tab storage is XSS-readable; broad legacy forms/contracts and placeholder standalone search remain debt. Real Telegram retention/duplicate-delivery windows and real multi-host recovery require operational testing.

Historical credential rotation, source/media rights and distribution terms, enforced repository controls and real staging/TLS/proxy/backup/restore/monitoring are not certified by this release preparation. No blanket source license is selected. [Final checklist](FINAL_RELEASE_CHECKLIST.md), [owner action record](OWNER_ACTION_CHECKLIST.md), [licensing choices](LICENSING_DECISION.md).

Only after review, merge, successful main verification, rights/rotation/settings confirmation and explicit owner approval may an annotated v1.0.0 tag and GitHub Release be created. Public visibility requires its own separate decision. Those actions are not part of this task.
