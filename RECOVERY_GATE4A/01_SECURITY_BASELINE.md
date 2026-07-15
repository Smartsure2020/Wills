# Security Baseline

Authentication:

- API uses bearer tokens.
- Recovery mode uses local Keycloak realm `elevate-protector`.
- Recovery frontend uses local client `elevate-web`.
- Local admin account UUID remains `1d8a851c-7f1d-4c05-a9aa-0cffb0df53e9`.

Token validation:

- Recovery mode uses OIDC discovery metadata from local Keycloak through the container backchannel.
- Recovery mode validates issuer, signing key, token lifetime, and expected `azp` or `aud`.
- Non-recovery mode now uses OIDC discovery/JWKS and HTTPS metadata.
- The old hardcoded RSA signing-key helper was removed.

CORS:

- Recovery local allowed origin: `http://localhost:5080`.
- Future staging origins are supplied by configuration through `Cors:AllowedOrigins` or `WILLAPP_CORS_ALLOWED_ORIGINS`.
- Wildcard credentialed CORS is not permitted.

Role and group handling:

- The active model uses application `Account` records and `ManageAll`.
- Keycloak groups are not yet mapped to application roles.
- Administrator/manage-all remains the privileged bypass.

Record-level authorization:

- `IRecordAuthorizationService` centralizes ownership checks.
- Access is denied by default when there is no current account.
- Customers are accessible to assigned users, creators, or active manage-all accounts.
- Documents inherit access through document creator or customer ownership.
- Flow controls and flow items inherit access through assigned, created, or customer ownership.

User provisioning:

- Historical identity-manager remains disabled.
- The client still calls an unavailable local identity-manager URL in recovery for create-account paths.
- A replacement design is documented in `03_IDENTITY_PROVISIONING_DESIGN.md`.

Application secrets:

- Real secrets are expected through ignored `.env.*` files or runtime secret providers.
- `.env.recovery.example` remains the committed example.
- `.env.recovery.local` remains ignored.

PostgreSQL credentials:

- Recovery Compose accepts credentials from ignored environment files.
- Example fallbacks are local dummy values only.
- No historical PostgreSQL values are committed by Gate 4A.

Document storage:

- Recovery mode uses `RecoveryStorageService`, which prevents AWS S3 access.
- AWS keys are blank in recovery Compose.
- Production S3 integration remains disabled for this branch.

Email:

- Recovery mode points at Mailpit.
- Production SMTP username/password are blank in recovery Compose.
- Production email remains disabled.

Logging:

- Global unhandled exceptions are logged with a request ID.
- Client responses are generic and do not include exception messages.
- Existing swallowed catch blocks remain documented for follow-up.

Exception handling:

- `GlobalExceptionHandler` returns safe ProblemDetails.
- Some controllers and client components still swallow exceptions locally; Gate 4A did not redesign every path.

Dependency advisories:

- Current NuGet and npm advisories are documented in `04_DEPENDENCY_ADVISORY_PLAN.md`.
- No broad upgrades were performed.

Container privileges:

- API recovery image runs as `USER app`.
- API and frontend recovery services use `no-new-privileges:true`.
- Keycloak/Postgres/Mailpit vendor images were not replaced.

Exposed ports:

- Frontend: `5080`.
- API: `5081`.
- Keycloak: `8081`.
- Mailpit SMTP/UI: `1025` and `8025`.
- Postgres services are internal only.

Browser security headers:

- Recovery nginx now sends CSP, X-Frame-Options, X-Content-Type-Options, Referrer-Policy, Permissions-Policy, and X-Permitted-Cross-Domain-Policies.
- HSTS is intentionally not forced on localhost.
