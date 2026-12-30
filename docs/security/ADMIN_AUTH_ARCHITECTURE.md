# Administrator identity and session architecture

## Implemented and locally verified

Normal API startup does not create an administrator. Normal non-development startup also refuses `APPLY_MIGRATIONS=true`; production schema changes require the explicit operator `--migrate` command, which forces seeding off. `Features/AdminAuth/AdminAuthentication.cs` registers ASP.NET Core Identity Core and its official EF stores against `Data/AppDbContext.cs`, an `IdentityUserContext<AdminUser>`. There is no public registration, password-reset or account-management endpoint. This dedicated store contains administrators only; storefront customers remain guests. Do not reuse it for customer registration without revisiting authorization.

`AdminUser` extends the library user with `Disabled` and `IsOwner`. Every enrolled account has the Admin privilege; owners additionally have the Owner claim. Role claims come from persisted state, never login/request payloads. Existing privileged controllers continue to use the `Admin` policy. Owner management is a trusted operator CLI, so no enterprise permission engine or new management UI is introduced.

Identity supplies normalized unique usernames, password hashing, lockout and concurrency stamps. Passwords require at least 16 characters and six distinct characters; known weak examples are rejected. Uppercase/symbol composition is not mandatory for long passphrases. PBKDF2-SHA512 uses the existing 210,000-iteration minimum through the library PasswordHasher; no custom password algorithm or reversible storage is used. Unicode/internal-space usernames remain compatible; trimmed usernames are bounded to 128 characters. Normalized uniqueness is case insensitive.

Five failed attempts lock an account for 15 minutes. Attempts on one user are serialized by a PostgreSQL row lock, making the counter shared across API instances. Unknown, disabled and locked accounts use a dummy library password verification and the same generic HTTP failure. This reduces obvious timing differences, not a constant-time network guarantee. The existing eight-attempt per-IP/minute limiter remains process local and is not a global distributed IP defense.

### Explicit operator commands

Run from a trusted host with the application's database/JWT settings available. Migrations are separate. Passwords are read from standard input, never command arguments. Use a masked prompt/secret-manager pipe; do not put credentials in shell history.

```powershell
# From backend/CompZona.Api after building; configure Development/user-secrets locally.
dotnet run --no-build --no-launch-profile -- --migrate
$password = Read-Host 'New owner passphrase' -MaskInput
$password | dotnet run --no-build --no-launch-profile -- --admin bootstrap my-owner
Remove-Variable password
```

| Operation | Command suffix | Behavior |
| --- | --- | --- |
| First owner | `--admin bootstrap USER` | Refuses if any account exists; password from stdin |
| Additional admin/owner | `--admin create USER admin` / `owner` | Requires an existing active owner and trusted operator access; password from stdin |
| Disable/enable | `--admin disable USER` / `enable USER` | Disablement fences existing sessions; enable clears temporary lockout |
| Rotate password | `--admin password USER` | Strong password from stdin; every previous session invalidated |
| Revoke all sessions | `--admin revoke USER` | Rotates security stamp and revokes rows without changing password |
| Set privilege | `--admin role USER admin` / `owner` | Revokes old sessions and prevents demoting the last enabled owner |
| Existing config migration | `--admin import-config USER` | First-account-only import of the matching legacy username and supported hash; never automatic |

`AdminProvisioning.cs` holds a transaction-owned PostgreSQL advisory lock around bootstrap/lifecycle/last-owner decisions. Concurrent first-owner attempts commit exactly one account. The last enabled owner cannot be disabled or demoted through the CLI. Accounts are disabled rather than deleted. Trusted operators already have host/database authority; commands are not a substitute for OS authorization or host audit. Audit rows record target IDs/actions without passwords, hashes or complete JWTs. They are not tamper-proof against a database administrator.

### Token and session lifecycle

Login still returns `token`, `username` and `expiresAtUtc`. HS256 is explicitly allowed; signed tokens, issuer, audience, signing key, expiration and lifetime are validated. The key must contain at least 32 UTF-8 bytes and must be generated from a cryptographic random source, not a human password. Lifetime is configurable from five to 30 minutes, default 15; clock skew is 30 seconds. Session expiry is checked independently in PostgreSQL. There are no refresh tokens.

The token carries subject, session ID, security stamp, name, roles and token ID. `AdminSessions` stores the account/stamp/expiry/revocation state, not a complete bearer. Every authenticated request checks the live account and session. Disabled users, revoked/expired sessions and rotated stamps fail closed. Database unavailability denies authentication rather than using stale permission caches. In-flight operations that passed authorization before revocation can still finish; revocation does not cancel committed work.

`POST /api/admin/auth/logout` revokes only the caller's session. Password/role changes and operator revocation invalidate all that account's old sessions. Signing-key replacement invalidates old signatures immediately; there is no silent old-key fallback. Plan key rotation and reauthentication explicitly.

The admin SPA retains bearer tokens in sessionStorage, with a memory fallback; it never restores persistent localStorage credentials. A rejected bearer clears state and returns to login. Logout sends the authenticated revocation request before clearing tab state. A failed request clears local state but explicitly says server revocation was not confirmed. A small existing-style sidebar action exposes logout. No credentials are bundled into either SPA.

Bearer storage is retained to preserve current same-origin/proxy contracts and avoid introducing cookie CSRF and refresh-token machinery in this slice. Same-origin XSS can still steal a tab token. TLS, CSP, safe rendering, short lifetimes and revocation reduce exposure; they do not remove that risk. MFA and breached-password screening are not implemented.

## Upgrade plan — requires operator action

Migration `20261230121452_PersistentAdminIdentity` only adds Identity/session/audit tables. It does not rename, rewrite or delete commerce data. Back up and rehearse the upgrade first. For an existing configured administrator, apply the migration, run `import-config` while the old private settings are available, verify the preserved credential, then remove legacy AdminAuth settings and rotate the exposed credential. Alternatively bootstrap a new owner only when no account exists. Never silently substitute a demo account.

Old JWTs lack session claims and must sign in again after cutover. This is an intentional, explicit session migration; the imported username/password hash is preserved. Do not mix old and new API versions during the authentication cutover. Identity downgrade refuses to delete account tables; recovery uses reviewed application/backup procedures.

If the last owner's password is lost or the account is temporarily locked, a trusted operator can use `password`/`enable`. If all owners were disabled or removed outside supported commands, follow a separately approved database/backup recovery; the CLI does not silently create a replacement owner. No live recovery or production migration has been executed.

## Implemented but not deployed / remaining risk

The original 45 backend regressions and new security suite have run against disposable PostgreSQL. Phase 5.1 retains that identity design on supported .NET 10 LTS (runtime 10.0.16 minimum) and reruns all 73 backend cases independently for private source and candidate. Historical migrations/model snapshot are unchanged. Exact counts and environments are in the [Phase 5.1 report](../refactoring/PHASE_5_1_PUBLICATION_REMEDIATION.md). Hosted CI, production TLS/proxy behavior, MFA, real operator access controls, audit retention and production credential rotation remain unverified owner/deployment work.
