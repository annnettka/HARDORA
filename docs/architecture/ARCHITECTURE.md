# HARDORA architecture (CompZona internals)

Current authentication and delivery ownership is described in the Phase 5 section below. Earlier phase sections retain historical architecture context and do not override the current Identity/session implementation.

CompZona is a modular monolith: one ASP.NET Core API, one PostgreSQL database and two separately built Vue SPAs. It retains existing routes, record shapes and deployment topology where feasible. Keeping commerce in one database lets inventory, orders, cart reconciliation and notification jobs commit together.

```mermaid
flowchart LR
  Store[Vue storefront] --> HTTP[HTTP controllers and access policies]
  Admin[Vue admin] --> HTTP
  HTTP --> Catalog[Catalog and Excel]
  HTTP --> Commerce[Cart and orders]
  HTTP --> Chat[Guest support chat]
  HTTP --> Upload[Admin image uploads]
  Catalog --> EF[EF Core and parameterized PostgreSQL operations]
  Commerce --> EF
  Chat --> EF
  EF --> PG[(PostgreSQL)]
  PG --> Worker[Notification worker]
  Worker --> Bot[Telegram]
  Bot --> Poller[Staff reply poller]
  Poller --> PG
  Upload --> Disk[(Persistent upload storage)]
```

| Boundary | Implementation |
| --- | --- |
| HTTP and startup | `Program.cs` delegates to `backend/CompZona.Api/Hosting/ApiApplication.cs` for service wiring, proxy trust, origin and rate limits, middleware and migrations. Controllers bind requests, authorize, apply transport budgets and map feature outcomes. Catalog controllers contain no EF queries. `PersistenceErrors.cs` maps catalog validation, uniqueness and concurrency failures to safe HTTP responses. |
| Catalog reads | `Features/Catalog/CatalogReader.cs` orchestrates primary lists/search/details/similar products. `LegacyCatalogQueries.cs` adapts the retained systems/peripherals routes. `CatalogFilters.cs` owns matching and stable ordering with explicit route-contract differences. `CatalogFacetFields.cs` derives specification columns from the same typed bindings used for product reads/writes; predicates and counts use all columns of an alias. `CatalogTaxonomy.cs` owns category/part aliases, type inference and fixed admin metadata. |
| Catalog contracts and writes | `DTO/ProductDtos.cs` exposes related list/search/detail response records, never the persistence entity. `ProductDetails.cs` owns flat SQL projection and response assembly. `ProductSpecifications.cs` declares 20 explicit typed subtype bindings once for reading, writing and facet columns. `CatalogMutation.cs` distinguishes create, legacy PUT, modern supplied-field PATCH and workbook contracts; `ProductMutationFields.cs` owns flat assignments and `CatalogMutationValidation.cs` enforces server invariants. `CatalogWriter.cs` stages changes and saves; import reuses its staging within one whole-file transaction. |
| Catalog interchange and persistence | `CatalogWorkbookFormat.cs` bounds/decodes OpenXML packages, `CatalogWorkbookRows.cs` adapts the same positional 12 columns, and import/export orchestrators handle persistence and narrow export projection. `Data/Configurations/ProductConfiguration.cs` holds existing EF mapping without a schema change. Excel is interchange, not a specification-complete backup. |
| Commerce | `Features/Carts/CartService.cs` scopes changes to a guest cookie, bounds quantities and checks build slots. `Features/Orders/CheckoutService.cs` owns price, stock, idempotency, receipt and transactional cart reconciliation. `AdminOrderService.cs` owns transition, reservation release, archive and actor audit. |
| Authentication and guest capabilities | `Features/AdminAuth` owns password hashing and JWT issuance/validation. `Features/Chat/GuestChat.cs` verifies an expiring cookie against a stored digest. Cart and chat are guest features. Checkout receipts intentionally omit private order data. |
| Outgoing delivery | `Features/Notifications` persists delivery intent with the business write and leases jobs. `NotificationWorker` calls the order and guest-message Telegram adapters, retaining retry/backoff and at-least-once external delivery. Outgoing job leases do not elect an incoming poller. |
| Incoming Telegram | `Services/TelegramPollingService.cs` consumes `ITelegramUpdateSource`. `Features/Chat/TelegramPollingStore.cs` elects one owner per bot using a dedicated, unpooled PostgreSQL session. `TelegramPollingSession.cs` commits the reply, unique update receipt and checkpoint together on that same connection; `TelegramReplyWriter.cs` retains support-chat/reply filtering and guest association. |
| Browser | `frontend/shared/apiClient.js` shares fetch/error and media URL behavior. Each SPA owns its API wrapper. `shared/catalogProduct.js` shares catalog identity, image selection and filter/category normalization; `shared/productPricing.js` retains Phase 1 price semantics. Storefront feature modules own catalog request state, saved products, configurator selection, checkout quoting and product loading. The similar fallback preserves the current product family. Admin API edits use version-required PATCH; the drawer supplies an optional version for deletion. Cart remains a shared store; chat timers and guest session state live in a composable. Admin feature modules own session, pagination, order mutations, editor media, inventory mapping and peripheral form defaults. |

Backend dependency direction is controller → feature → EF/model. The concrete EF services and some request DTOs are shared across features. This is pragmatic for a single deployment, and those dependencies would make separate module deployment expensive. PostgreSQL is part of the design: row locks, advisory locks, array matching, filtered indexes and triggers are deliberate. A generic repository or a service per feature would add coordination without solving a demonstrated problem.

Incoming polling uses the configured bot's numeric identity, never its secret token, for durable stream identity. Only the advisory-lock owner polls/processes. The physical database session stays open for ownership, is checked during long polling and is closed on shutdown or failure. Reply writes and checkpoint commits cannot migrate to a replacement database session. A standby acquires after release; no TTL lease or separate fencing service is required because every incoming side effect is in the owning PostgreSQL transaction. Losing the session cancels the remote request; an in-flight remote request may briefly overlap a successor, but a stale owner cannot commit database work.

`TelegramPollingCheckpoints` stores the next offset and binds the stream to its configured support chat. `TelegramUpdateReceipts` deduplicates bot/update IDs without storing transcripts. Processing is sequential, stops at the first error and advances only after commit. Restart uses the persisted offset. After one idle day, the owner conservatively probes from zero, retaining receipts, before Telegram can randomize IDs after a week; it never uses a negative offset. Accepted staff replies are also unique by Telegram chat/message ID. Irrelevant, bot, non-text, non-reply and unmapped messages are deliberately acknowledged without creating a customer message, preserving the existing filtering contract.

This provides retryable incoming processing and idempotent committed replies, not end-to-end exactly-once Telegram delivery. There is no raw-payload inbox: failed transactions rely on Telegram redelivery and its finite retention. A prolonged failure can exceed that retention. The existing outgoing send-before-local-save window can duplicate a send or leave an early reply unmapped. Operators must monitor polling failures, database connectivity and pending outgoing jobs.

All instances of one bot must share the same database and support-chat configuration, use a direct or session-affine PostgreSQL connection (not a transaction/statement pool), and have no competing webhook/poller deployment. Stop the old uncoordinated pollers before enabling this version; do not mix the old and new polling protocols. Migration `20261228165104_DurableTelegramPolling` is additive and requires the normal reviewed migration procedure. Support-chat or bot replacement requires an explicit mapping/checkpoint review. See Phase 2 Telegram implementation and verification (private historical reference omitted from this source export) for guarantees, tests and limits.

Catalog search has bounded pages, deterministic tie breaks and optional bounded facets. `facetsOmitted` distinguishes a skipped or over-budget calculation from a complete empty result. Storefront grids supply curated filter options and opt out. SQL filters/counts/paging execute in PostgreSQL; search projects only required flat/specification fields, and export projects its 12 columns. Specification getters/setters are explicit typed delegates; expression construction from their declared column names only assembles SQL projections and predicates. There is no reflective per-product mapper, generic repository or new application framework.

Compatibility endpoints preserve their distinct arrays/envelopes, matching and page rules. Primary CSV-token filters intentionally differ from exact legacy systems matching. Backend effective price remains `SalePrice ?? Price`, including zero and above-base sales. Legacy PUT keeps its historical replacement/preservation rules and optional version. Modern PATCH requires the current opaque `rowVersion`, preserves omitted fields and clears explicitly supplied nullable/optional values; database-required text clears to empty text. Required fields cannot clear. Public detail omits the version. Existing DELETE remains available; modern callers can fence it with `If-Match`. Import versions protect edits racing the import, but an old offline workbook has no version column and cannot prove freshness.

The wide product row, broad legacy input vocabulary, string-valued inventory, historical required-text/nullability mismatch and presentation-heavy Vue editors remain compatibility constraints. Native EF mapping was extracted without changing the model or migrations. Module boundaries are conventions within one project, not independent assemblies. See Phase 3 catalog implementation (private historical reference omitted from this source export) for frozen HTTP characterization, intentional compatible fixes, actual PostgreSQL plans, verification and remaining debt.

For source inventory, exact test coverage and remaining boundaries, see the remediation audit (private historical reference omitted from this source export). For schema operations, see [migration validation](MIGRATION_VALIDATION.md).

## Vue frontend boundaries after Phase 4

The two SPA entries and Vite configurations are preserved. Pages coordinate features and presentation; the admin shell coordinates tabs and drawers. No new state dependency, universal form engine or cross-SPA session was introduced. Shared modules import neither SPA, and neither SPA imports the other. `shared/ui` intentionally depends on Vue for modal lifecycle behavior.

| Responsibility | Current owner |
| --- | --- |
| HTTP/product vocabulary | `frontend/shared/apiClient.js`, `catalogProduct.js`, `productPricing.js`, `contracts/catalog.ts`; each SPA keeps its API adapter. Effective price remains `SalePrice ?? Price`, including zero/above-base sales. |
| Async work | `shared/async/requestGate.js` owns cancellation/generation checks. `orderedQueue.js` serializes cart operations. Cancellation never promises rollback of a sent write. |
| Catalog | `src/features/catalog/useCatalogPaging.js` owns sort/page/append/retry. `catalogCardModels.js` names distinct display projections. `useCatalogFilters.ts` shares selection/range/panel behavior; family schemas and labels remain local. |
| Products/saved state | `src/features/products` owns loading/SEO/specifications, related reads, gallery/slideshow, local reviews and cart navigation. `savedProducts` owns reference-counted subscriptions, snapshots and guarded comparison refresh. Denied storage retains tab memory without persistence guarantees. |
| Checkout | `src/features/checkout/form.js` owns advisory validation/DTO mapping; quote, submit/reconciliation and scrolling have separate owners. Only confirmed persistence plus successful cart refresh resets the retry key. The confirmation marker stores no customer payload. Server totals, stock and validation remain authoritative. |
| Configurator | `src/features/configurator` separates selection/persistence, normalization, lazy opened-group loading, picker filtering and atomic cart submission. Saved IDs accept documented legacy aliases; deliberate newer choices override restoration. Existing hardware estimates remain advisory. |
| Admin products | `admin/features/products` separates typed defaults/hydration, changed-field PATCH, current-version sessions, image policies and combo behavior. Null clears, omission preserves and arrays replace deliberately. Nineteen subtype components retain options/layouts. |
| Admin auth/lists/orders | Guarded session/list/order composables own current requests. Only the current auth attempt accepts a token; sessionStorage is optional with memory fallback. Status saves capture ID/version and use the committed response. Server authorization is unchanged. |
| Excel/DOM/lifecycle | `admin/features/importExport/useExcelTransfer.ts` owns transfer/completion/download URL cleanup. `shared/ui/useDialogFocus.js` owns modal keyboard behavior; style leases restore prior values. Editor labels are associated without layout wrapping. Chat, banners, toasts, galleries, URLs and scroll tasks have disposal. |

The earlier Browser row describes the historical Phase 3 baseline; this section and the Phase 4 report (private historical reference omitted from this source export) describe the current frontend. Large drawers/subtype forms retain cohesive field templates, styles and option declarations while orchestration lives in focused features. The backend remains the existing modular monolith; no persistence/schema change occurred.

Limits: boundaries are import conventions rather than separate packages; much storefront code is JavaScript with `checkJs: false`; runtime DTO schemas are incomplete. Curated taxonomy, static reviews, display fallbacks, the standalone search placeholder and offline snapshots remain explicit debt. Eight frozen image comparisons verify representative Windows/Edge cases with controlled fallback fonts, not every browser/font/page. Production security, historical credential rotation, licensing and hosted CI are not certified by these local gates. See the Phase 4 report for exact results and unverified scenarios.


## HARDORA presentation ownership (Phase 4B)

The public brand is HARDORA; solution/namespaces, API contracts, authentication and persisted browser keys retain CompZona technical identifiers for compatibility. `frontend/shared/brand.js` owns the portfolio name/default reserved origin, and `src/config/publicContact.js` owns explicitly fictional public contacts. Route/product SEO uses `VITE_PUBLIC_SITE_URL` with the same demonstration fallback. Backend Telegram/customer records are unchanged.

Both SPA entries import `frontend/shared/theme.css`: neutral light surfaces, restrained Tiffany detail, darker accessible action color, common focus/motion treatment and limited glass surfaces. Existing local style owners retain their layout/responsive rules and consume semantic tokens. Banner content is accessible HTML with a conceptual generated illustration, rather than baked-in old branding. Existing banner disposal/navigation remains; reduced motion disables autoplay. Mobile admin tables scroll inside the workspace. See Phase 4B brand/UI refresh (private historical reference omitted from this source export) for actual verification and the intentionally versioned screenshot set; original Phase 4 screenshots remain historical evidence.


## Phase 4C — theme ownership and isolated development host

Both Vue entries load the shared `themeBootstrap.js` before mounting. `themePreference.js` owns validated light/dark values, the `hardora:theme` storage key and root attributes/native color scheme; `ui/ThemeToggle.vue` owns user interaction and lifecycle-bound synchronization listeners. These presentation modules do not depend on cart, API, pricing, authentication or database code. Preferences are origin-local, so the two development ports intentionally store independent selections. Shared `theme.css` contains both palettes, semantic color channels and clean-tech refinements; feature styles consume those values. No third-party UI framework, font download or new dependency was added.

The header owns navigation and an explicitly scoped systems search that supplies `q` to the existing systems page. The page passes its initial query through the existing server-backed catalog search; business filtering/paging remains in the same feature modules. `CategoryPaths.vue` is presentational route navigation. Existing routes, APIs, persistence keys, admin edits and checkout semantics remain compatible.

`scripts/dev.mjs` is an explicit local-demo orchestration tool, not an application/backend layer. It starts task-owned loopback PostgreSQL on 21135, current API on 5249 and the existing Vite entries on 5174/5173. It generates local ignored credentials, applies migrations/seeding only to its dedicated `hardora_dev` database, disables real Telegram, verifies catalog and auth readiness, and retains data on shutdown. It fails on occupied ports and stops only its own children. Existing configured-database startup is retained. See Phase 4C evidence (private historical reference omitted from this source export).

## Phase 5 — persistent administrator and delivery boundaries

`Features/AdminAuth` now owns the dedicated administrator entity, library-backed credentials, persisted sessions and transaction-protected provisioning operations. `AppDbContext` derives from the official Identity user context and retains all commerce mappings; the additive migration adds Identity/session/audit tables without replacing orders/catalog/chat. Every enrolled account is an administrator; `IsOwner` grants the additional owner claim and protects lifecycle invariants. There is no customer registration in this store.

`Hosting/AdminCommand.cs` and `Program.cs` are trusted composition/CLI entry points. Normal production startup creates no administrator and refuses automatic migrations; `--migrate` is an explicit operator operation. `import-config` preserves an old configured username/hash only when invoked explicitly before authentication cutover. Backend policies still fence all privileged HTTP families. JWT signatures/issuer/audience/expiry plus current account/stamp/session state are checked on every bearer; no cached stale authorization or refresh-token system was introduced.

```mermaid
flowchart LR
  Operator[Trusted operator CLI] --> Provision[Provision / rotate / disable / role / revoke]
  AdminUI[Existing Vue admin] --> Login[Login / me / logout]
  Provision --> Identity[Identity EF user store]
  Login --> Identity
  Login --> Sessions[(Session and audit rows)]
  Bearer[Privileged bearer request] --> Policy[Signature + claims + live session/account]
  Policy --> Existing[Existing catalog / order / upload services]
  Policy --> Identity
  Policy --> Sessions
```

The admin SPA keeps tab/memory bearer storage. It sends server revocation before clearing state, reports unconfirmed revocation honestly, and fences late 401/logout completions so old requests cannot clear a newer login. A small existing-style sidebar logout action is the only intentional UI addition; commerce flows and both themes remain.

`scripts/provision-demo.mjs` is explicit synthetic tooling, guarded to named loopback demo/test databases. Normal API startup never imports its credentials. CI uses disposable PostgreSQL and least-privilege SHA-pinned actions; trusted-main delivery uses immutable artifacts and a manual protected production environment. VPS/systemd/Nginx templates and publication export tooling are separate from runtime feature modules. No deployment, source license, media rights or public-history approval is implied. See [admin architecture](../security/ADMIN_AUTH_ARCHITECTURE.md), [CI/CD](../devops/CI_CD_ARCHITECTURE.md) and Phase 5 evidence (private historical reference omitted from this source export).

## Phase 5.1 — runtime and publication media

The modular monolith now targets .NET/ASP.NET Core/EF Core 10 LTS with Npgsql EF 10 against PostgreSQL 16. Historical migration code and the model snapshot remain intact; EF model comparison reports no schema change. The Identity/JWT/session architecture, request/response contracts, catalog/pricing/cart/order/chat services and production migration gate are retained. `global.json` and project runtime minimums make supported servicing requirements explicit.

Media rendering remains a frontend concern. Both entry points install one capture listener on their application root, remove it on app unmount and resolve failed images to a labeled local placeholder. The listener never modifies product DTOs, stored image URLs or order snapshots. Product-detail normalization supplies that same neutral fallback for an empty gallery. Both Vite applications serve approved shared public assets under their respective base paths; original geometric SVGs replace unknown-rights UI artwork without adding an icon framework or font CDN.

The exporter is a developer/publication tool, not a runtime feature dependency. It copies only source and digest-reviewed media, excludes every runtime-upload path regardless of extension/tracking state, substitutes explicitly synthetic reviews and enables `publicationMode.js` only in the candidate. `PublicationNotice.vue` labels that mode in both SPAs. Separate source-only manifests/hygiene checks and disposable verification copies keep public source independent of private data, builds, logs and old Git ancestry. [Phase 5.1 evidence](../refactoring/PHASE_5_1_PUBLICATION_REMEDIATION.md) distinguishes local verification from owner/hosted approval.
