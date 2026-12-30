# HARDORA

A Ukrainian PC-commerce portfolio application: ready-made systems, components and peripherals, a PC configurator, guest cart/checkout, support chat and a separate administration workspace. The project demonstrates a modular ASP.NET Core API, PostgreSQL transactions and a feature-oriented Vue frontend with light/dark themes.

**Portfolio/demo, not a claim of production adoption or payment processing.** The sanitized export visibly labels both SPAs as demonstrations and uses synthetic reviews without customer photos. Public contacts use reserved demonstration destinations. Original private Git ancestry contains exposed credentials and must not be published. The application targets supported .NET 10 LTS; ownership/license, credential rotation and hosted/operational approval remain release gates. No hosted CI badge or deployment success is claimed.

![HARDORA light homepage](docs/screenshots/home-light.png)

## Product and technology

| Area | Implementation |
| --- | --- |
| Shopping | Server-filtered/paged systems, components and peripherals; product detail/gallery, browser-local favorites/comparison |
| Commerce | Cookie-scoped guest cart; server-authoritative quotes, prices and stock; transactional/idempotent checkout and versioned order management |
| Configurator | Lazy category loading, saved selection restoration and one validated atomic cart submission; hardware estimates remain advisory |
| Administration | Persistent operator-provisioned accounts, product/subtype editors, order transitions, bounded Excel import/export and image uploads |
| Support | Expiring guest chat capability; durable outgoing Telegram jobs and coordinated incoming polling/checkpoints |
| Presentation | Vue 3, Vue Router, Vite, selected TypeScript helpers, native system typography and a shared restrained Tiffany/neutral theme |
| Persistence/runtime | ASP.NET Core / EF Core 10, Npgsql EF 10, PostgreSQL 16, official Identity EF stores, JWT bearer auth; internal CompZona names remain compatible |
| Verification | xUnit + disposable PostgreSQL, Node units, Playwright fixtures/live API journeys, pinned Linux/Chromium visual target, bounded offline SAST, dependency/secret/workflow checks |

No payment gateway is implemented: checkout records the selected payment method and order. Catalog sale semantics remain `SalePrice ?? Price`, including valid zero and above-base legacy values. Real order totals are calculated by the backend. Modern PATCH distinguishes omitted fields from explicit null and requires the current row version.

## Architecture

```mermaid
flowchart LR
  Store[Vue storefront] --> API[HTTP API and authorization]
  Admin[Vue admin] --> API
  CLI[Trusted operator CLI] --> Identity[Identity accounts and sessions]
  API --> Identity
  API --> Catalog[Catalog / media / workbook]
  API --> Commerce[Cart / quote / orders]
  API --> Chat[Guest chat]
  Identity --> PG[(PostgreSQL)]
  Catalog --> PG
  Commerce --> PG
  Chat --> PG
  PG --> Jobs[Durable notification / polling workers]
  Jobs <--> Telegram[Configured Telegram bots]
  Catalog --> Uploads[(Persistent uploads)]
```

This is one modular monolith and database, not microservices. Controllers delegate to concrete feature services; EF transactions coordinate inventory, orders, cart and notification intent. There is no generic repository or extra application framework. Backend modules include AdminAuth, Catalog, Carts, Orders, Chat, Notifications and Media. Shared browser modules own API/price/catalog vocabulary, async gates, theme preference and UI lifecycle; each SPA retains its own orchestration. See [architecture](docs/architecture/ARCHITECTURE.md) and [admin identity](docs/security/ADMIN_AUTH_ARCHITECTURE.md).

| Directory | Purpose |
| --- | --- |
| `backend/CompZona.Api` | API, feature services, Identity, EF model/migrations and workers |
| `backend/CompZona.Api.Tests` | HTTP/security contracts and real PostgreSQL regressions |
| `frontend/src` | Storefront pages, components and feature modules |
| `frontend/admin` | Separate admin entry, session/list/editor/order features |
| `frontend/shared` | Both-SPA contracts, API adapter, pricing, themes and lifecycle helpers |
| `scripts`, `.github`, `deploy` | Isolated demo, scans/export, verification and operator delivery templates |
| `docs` | Security, architecture, deployment, publication and actual verification evidence |

## Isolated local demo — Windows

Requirements: Node.js 24/npm, Python 3 for publication/release validators, .NET 10 SDK **10.0.405 or a newer stable 10.0 feature band**, ASP.NET Core and .NET runtime **10.0.16 or a newer 10.0 patch**, and PostgreSQL 16 (`initdb`, `pg_ctl`, `psql`, `createdb`). `global.json` keeps the SDK on the stable .NET 10 line; both projects require runtime 10.0.16 or newer. Install current patches from [Microsoft .NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). No system runtime is installed by the project.

```powershell
npm.cmd --prefix frontend ci
npm.cmd --prefix frontend/admin ci
npm.cmd --prefix frontend run dev:stack
```

The launcher builds the API, creates a separate persistent demo database under ignored `.artifacts/local-dev`, explicitly migrates/provisions a synthetic account, and starts all three services. It never selects a configured production database; Telegram is disabled. Set `HARDORA_PG_BIN` if PostgreSQL is not in `C:/Program Files/PostgreSQL/16/bin`. Generated login details stay in `.artifacts/local-dev/demo-credentials.json`, not in source or browser bundles. Ctrl+C stops owned services and retains demo data. Occupied ports fail clearly rather than switching ports or killing another process.

| Service | Local URL |
| --- | --- |
| Storefront | `http://127.0.0.1:5174/` |
| Admin | `http://127.0.0.1:5173/manage-editor-portal-isr/` |
| API health | `http://127.0.0.1:5249/health` |
| Isolated demo PostgreSQL | `127.0.0.1:21135`, database `hardora_dev` |

`npm.cmd --prefix frontend run dev:stack -- --smoke` verifies catalog/database access through both proxies plus admin authentication, then stops. Storefront/admin preferences are origin-local, so the two dev ports maintain independent themes.

Fresh demo seeding supplies two explicitly labeled systems with neutral image placeholders. Parts/peripherals start empty; populate synthetic examples through the admin editors to explore your own configurations. Automated real-API configurator and catalog-family journeys create their own isolated sample products. Existing demo/catalog rows are never replaced by seeding.

## Configured development and first owner

Use a local PostgreSQL role/database you control. `.env.example` documents settings but ASP.NET Core does **not** automatically load that file. Use environment variables or .NET user secrets; keep real credentials out of commands saved in shared logs.

```powershell
dotnet build CompZona.sln
# Supply a private LOCAL connection string through a prompt or secret manager.
dotnet user-secrets set --project backend/CompZona.Api ConnectionStrings:DefaultConnection '<local-connection-string>'
dotnet user-secrets set --project backend/CompZona.Api Jwt:Key ([Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)))
$env:ASPNETCORE_ENVIRONMENT = 'Development'
Push-Location backend/CompZona.Api
dotnet run --no-build --no-launch-profile -- --migrate
$ownerPassword = Read-Host 'New owner passphrase, at least 16 characters' -MaskInput
$ownerPassword | dotnet run --no-build --no-launch-profile -- --admin bootstrap my-owner
Remove-Variable ownerPassword
Pop-Location
```

Then start the API (`dotnet run --project backend/CompZona.Api --launch-profile http`) and each SPA (`npm.cmd --prefix frontend run dev`, `npm.cmd --prefix frontend/admin run dev`) in separate terminals. The storefront command alone does not start the backend/admin/database. API health alone does not prove catalog/database readiness.

Required runtime settings are the PostgreSQL connection and strong JWT key; issuer/audience and 15-minute lifetime have explicit defaults. Production also needs allowed hosts/origins, exact trusted proxy settings and any authorized Telegram credentials. Normal startup creates no administrator. Passwords use Identity's adaptive hasher, persisted lockout and per-request session/account validation. Logout revokes a session on the server; disabling/password/role rotation invalidates old sessions. Bearer tab storage remains XSS-readable. MFA is not implemented. [Provisioning, import/cutover and recovery](docs/security/ADMIN_AUTH_ARCHITECTURE.md).

| Setting | Purpose |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | Private PostgreSQL connection; use only an isolated database for demos/tests |
| `Jwt__Key` | Cryptographically random signing key, at least 32 bytes; never bundle into Vite |
| `Jwt__Issuer`, `Jwt__Audience`, `Jwt__ExpiresMinutes` | Compatible issuer/audience and bounded 5–30 minute sessions, default 15 |
| `APPLY_MIGRATIONS`, `APPLY_SEED` | False normally; explicit operator migration, seed only in Development |
| `HARDORA_PG_BIN` | Optional PostgreSQL binary directory for the isolated launcher |
| `COMPZONA_VITE_API_TARGET`, `VITE_API_BASE` | Development/preview API target and browser API path; defaults are loopback API and `/api` |
| `COMPZONA_TEST_POSTGRES`, `COMPZONA_LIVE_POSTGRES` | Separate disposable backend/live-test databases; never production |

Telegram is optional and disabled in the isolated demo. No production account, bot token, database password or known default admin is supplied. The demo launcher generates ignored synthetic credentials and invokes the trusted provisioning CLI explicitly.

## Database and verification

Migrations are additive/reviewed and production execution is an explicit `--migrate` operator step. Ordinary production startup rejects a migration flag and never seeds. Back up and rehearse restoration first; destructive schema rollback is not promised. Existing configuration accounts need explicit import before the authentication cutover; old sessions sign in again. [Migration/deployment procedure](docs/devops/DEPLOYMENT_RUNBOOK.md).

Set `COMPZONA_TEST_POSTGRES` to a disposable loopback PostgreSQL connection named `compzona_test`, with a synthetic role allowed to create isolated test databases. Set `COMPZONA_LIVE_POSTGRES` separately to `compzona_live_test`. Never use production settings.

```powershell
dotnet tool restore
dotnet build CompZona.sln -c Debug
dotnet build CompZona.sln -c Release
dotnet test CompZona.sln
# Model/script checks do not update a database.
dotnet ef migrations has-pending-model-changes --project backend/CompZona.Api
npm.cmd --prefix frontend run test:frontend
npm.cmd --prefix frontend run lint
npm.cmd --prefix frontend run typecheck
node scripts/check-frontend-format.mjs
npm.cmd --prefix frontend exec -- playwright install chromium
npm.cmd --prefix frontend run test:browser
npm.cmd --prefix frontend run test:live
npm.cmd --prefix frontend run build
npm.cmd --prefix frontend/admin run build
npm.cmd --prefix frontend audit
npm.cmd --prefix frontend/admin audit
```

Backend PostgreSQL facts/theories require the disposable setting; missing infrastructure is not a passed integration suite. The owner-selected canonical visual target uses the digest-pinned Playwright/Chromium Linux container and controlled OFL Noto fonts. Use the **Canonical visual comparisons** Actions workflow with target `canonical`, record `false`, or normal Verification. Its 44 images have a separate `hardora-canonical-v1` namespace; comparison cannot refresh them. [Environment and commands](frontend/tests/visual/README.md), [Phase 5.3 scope/evidence](docs/devops/PHASE_5_3_VISUAL_AND_SAST.md).

The historical `hardora-publication` Windows images remain unchanged. Their diagnostic uses workflow target `windows`, or `$env:PLAYWRIGHT_CHANNEL='msedge'` and `npm.cmd --prefix frontend run test:visual` on the original platform; cross-platform pixel equality is not claimed. `test:publication` captures synthetic documentation using actual application assets. [Independent initial candidate results](docs/refactoring/PHASE_5_1_PUBLICATION_REMEDIATION.md) and [hosted Phase 5.2 results](docs/devops/PHASE_5_2_HOSTED_CI.md) remain separate records.

Before publication, scan a **frozen source-only export**, keeping installs/builds/logs in a separate verification copy:

```powershell
node scripts/check-public-media.mjs '<frozen-export-path>'
node scripts/check-public-tree.mjs --root '<frozen-export-path>'
python scripts/verify-public-manifest.py '<frozen-export-path>'
# Run the checksum-pinned Gitleaks policy against that exact export as well.
```

## CI and delivery

PR/push/manual Verification restores/builds both apps, runs PostgreSQL/browser tests, lint/types/format/model/dependency checks, canonical visuals and redacted scans. Actions are SHA-pinned with least privilege. Bounded SAST adds Roslyn Security/All and pinned Semgrep CE/local JS/TS/Vue-script policies; the source-mounted scanner has no network or telemetry. Native private CodeQL remains explicitly blocked by account entitlement and is not reported as successful. Exact hosted outcomes belong to the commits/runs linked in [Phase 5.3](docs/devops/PHASE_5_3_VISUAL_AND_SAST.md). Original private history/uploads remain excluded. [CI/CD design](docs/devops/CI_CD_ARCHITECTURE.md).

Delivery is manual, consumes a verified immutable main artifact, stages it first and checks production reviewer protection before promotion. Nginx/systemd/SSH templates retain the existing VPS topology and persistent data/uploads. Production credentials, environment rules, TLS, backup/restore and deployment have not been configured or executed here.

## Screenshots and limitations

These are deterministic synthetic fixtures, not production/customer screenshots. Product media use original conceptual artwork; documentation captures substitute original geometric icons for unverified legacy raster icons. No operational credentials are shown.

| Dark home | Catalog |
| --- | --- |
| ![Dark theme](docs/screenshots/home-dark.png) | ![Catalog](docs/screenshots/catalog.png) |
| Product | Configurator |
| ![Product](docs/screenshots/product.png) | ![Configurator](docs/screenshots/configurator.png) |
| Cart | Admin |
| ![Cart](docs/screenshots/cart.png) | ![Synthetic admin](docs/screenshots/admin.png) |

Remaining limitations include no payment provider/MFA, process-local IP limits, signature-only image validation, large curated editor forms, static marketing/review claims needing owner review, placeholder standalone search and unresolved operational/platform verification. Hosted CI, real HTTPS/Telegram, production-scale performance and full accessibility certification are not established by local tests.

The public application uses original geometric SVG icons, a labeled unavailable-image placeholder, conceptual HARDORA artwork and system fonts; no icon/font CDN is required. Missing product media never rewrites stored product/order data. Runtime uploads and all unreviewed legacy photos/icons/fonts are excluded from export. [Media provenance and per-file digests](docs/publication/MEDIA.md) describe each included group.

No blanket source LICENSE has been assigned without owner approval. Establish source ownership/contributor permissions and approve the recorded original media before choosing a license. Confirm historical credential rotation separately; local scans do not rotate credentials. [Public release gates](docs/publication/PUBLIC_RELEASE_CHECKLIST.md) must be completed before creating a new public repository. Do not publish this private ancestry or use a mirror push.
