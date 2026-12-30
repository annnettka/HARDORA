# Initial repository audit

Baseline `b7f734c` on `main`, with pre-existing changes in 48 tracked build-output files. Created `codex/compzona-refactor` from that commit. Baseline builds of the .NET solution and both Vue applications passed. No tracked test projects, CI jobs, infrastructure manifests, or deploy scripts were present. Both Vue builds used existing local dependencies. Docker was installed but the engine did not answer at baseline.

## System map

The storefront and admin are separately built Vue 3 SPAs. Vite proxies `/api` and `/uploads` to port 5249 in development. Both use fetch-based API clients. The storefront mixes JavaScript and TypeScript and uses shared reactive state and browser storage. The admin is a separate SPA with bearer authentication and its own product adapters. ASP.NET Core controllers use scoped EF Core directly. The PostgreSQL model includes products with wide subtype fields, carts and items, orders with owned customer/delivery data and order items, and chat sessions and messages. Local uploads are served from `wwwroot/uploads`. Outbound order notifications and a hosted support-chat polling service talk to Telegram.

## Findings at baseline

| Severity | Classification | Evidence and impact |
| --- | --- | --- |
| Critical | Confirmed | `backend/CompZona.Api/appsettings.{Development,Production}.json` and tracked publish copies contain populated database credentials, signing keys, plaintext administrator passwords and Telegram credentials. Checkout PII, writes and bot access could be exposed if values are live. |
| High | Confirmed | `Controllers/OrdersController.cs:77` trusts client prices, titles, total and status. A direct anonymous request can change the stored sale and Telegram notification. Idempotency retries return a previous order including contact details solely by key. |
| High | Confirmed | `Controllers/AdminAuthController.cs:31` verifies a plaintext password and has no attempt limit. `Program.cs` checks issuer, audience, signature and expiry but accepts any supported compatible signing algorithm. |
| High | Confirmed | `Services/TelegramService.cs:34` puts the bot token in a URL logged by HttpClientFactory and logs Telegram response bodies. Sensitive files also exist in tracked generated outputs and a legacy local database. |
| High | Confirmed | `Controllers/UploadsController.cs:13` writes arbitrary decoded bytes into a publicly served directory based on metadata substring matches. No application-level size limit or image signature check exists. |
| Medium | Confirmed | `Program.cs` falls back to any CORS origin, automatically migrates and seeds in development, and registers the chat controller dependency only when the bot is enabled. Chat requests fail to activate the controller when disabled. |
| Medium | Confirmed | `Controllers/ProductsController.cs:576` computes facets synchronously by materializing full rows. Public search caches attacker-controlled combinations in an unbounded cache. Public list is unpaged and supports existing bulk consumers. |
| Medium | Confirmed | `ProductsController.cs:1395` and `:1746` duplicate large mappings with different null/update semantics. The class also owns projections, filters, facets, CRUD and Excel. Several frontend views combine layout, state, network, and rules. |
| Medium | Confirmed | `Controllers/ProductsController.cs:2113` loads Excel in memory and can query twice per row. `frontend/src/pages/Configurator.vue:826` performs a series of cart mutations with possible partial completion. |
| Medium | Risk | `Controllers/ChatController.cs` treats a session UUID as a bearer capability. Cart identity uses a 30-day opaque cookie. Capability disclosure, race conditions, and anonymous resource abuse need explicit review. |
| Medium | Risk | `Models/Product.cs:234` uses a byte-array timestamp as a concurrency token. The PostgreSQL migrations need review for automatic rotation. Most catalog string filters transform columns or use contains searches, which may bypass B-tree indexes. |
| Medium | Confirmed | `frontend/admin/api.js` uses persistent web storage for admin JWTs. `frontend/src/pages/Account.vue` maintains local profile and order displays. These do not constitute a backend customer identity system. |
| Low | Confirmed | Tracked IDE caches, database sidecars, ZIP, Vite timestamp files and nested build/publish outputs obscure the source tree. Several fallback or legacy modules lack callers. |

Paths under the API in this table are relative to `backend/CompZona.Api`. Line numbers reference the baseline. Confirmed means the behavior is present in source. External credential validity and production reachability were not probed.

The feature inventory records entry points, persistence, and verification scope in [Architecture](ARCHITECTURE.md).
