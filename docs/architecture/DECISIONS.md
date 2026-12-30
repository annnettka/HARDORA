# Architecture decisions

## 1. Modular monolith with feature services

A layered design was practical for shared hosting and persistence, but keeping all feature logic in controllers made catalog changes hard to review. Separate Clean Architecture projects would require cross-project DTO translation and persistence abstractions for an application that deploys as a single service. A vertical slice per endpoint would scatter closely related search and Excel rules. The chosen structure uses feature modules within the existing API project, with ASP.NET Core and EF Core as the HTTP and persistence boundaries. Existing Telegram interfaces remain integration seams.

## 2. Preserve contracts around focused Vue modules

The two Vue apps have separate deploy paths and different permissions. Retaining their Vite entry points avoids a release coupling and keeps existing CSS, templates, and route aliases. Extracting feature logic from the largest pages makes behavior testable without migrating every JavaScript component to TypeScript.

## 3. Derive checkout prices from the catalog

The client supplies product IDs, quantities, delivery details, and an optional quote. The API applies the existing coupon and calculates the final amount. If the quote differs, the API returns 409 and the storefront reloads cart prices before the user confirms again. Legacy checkout builds still send the promo code within the structured comment and remain supported. Historical orders and administrator edits retain their existing snapshot fields. The configurator uses one batch request to add the selected parts atomically.

## 4. Keep the admin bearer contract and remove plaintext configuration

Retain the admin login response and claims. Use an ASP.NET Core Identity password hash, HMAC SHA-256 validation, explicit issuer and audience checks, a bounded token lifetime and IP-based login limiting. The admin browser stores the token in tab storage and clears legacy persistent storage. Rollout needs a new signing key and administrator hash. Signing-key rotation invalidates outstanding tokens.

## 5. Repair PostgreSQL drift additively

Keep migration IDs and the existing tables and relationships. Repair the historical index guard to allow a clean installation, and append a migration for columns assumed by the runtime model. Rotate the byte-array concurrency token with a PostgreSQL trigger without changing its representation or rewriting existing rows. Compatible column additions and relaxed nullability are retained on downgrade to protect data. Review the unique index creation on a sanitized production snapshot before applying.
