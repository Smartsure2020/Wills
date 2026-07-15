# Gate 4A Summary

Date: 2026-07-15
Branch: `recovery/gate-4a-security-foundation`
Base: `d1d1a27 test: close fresh local wills bootstrap`

Gate 4A adds a local security-hardening foundation for a later isolated staging deployment. It does not restore historical data, enable production services, or deploy publicly.

Completed scope:

- Tightened API JWT validation to use OIDC discovery/JWKS outside recovery instead of the historical RSA signing-key helper.
- Preserved local recovery OIDC settings for `http://localhost:8081/realms/elevate-protector`.
- Replaced wildcard credentialed CORS behavior with explicit origins.
- Added central record-level authorization for customer, document, flow, calculation, and assignment paths.
- Added safe global exception logging with request IDs and generic client responses.
- Added frontend security headers in the recovery nginx config without forcing HSTS on localhost.
- Added `no-new-privileges` to recovery API and frontend containers.
- Added focused Gate 4A recovery/security tests.
- Removed unused hardcoded RSA helper files.

Gate 4A boundaries preserved:

- .NET 8 remains the baseline.
- No .NET 10 upgrade was attempted.
- No historical PostgreSQL connection was made.
- No historical Keycloak modification was made.
- Identity-manager remains disabled.
- AWS S3 remains disabled in recovery mode.
- Production email remains disabled.
- No historical or business data was invented.
- No public deployment was attempted.

Gate 4A status: complete after final verification.
