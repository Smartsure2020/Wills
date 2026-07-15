# Security Test Results

Focused recovery/security tests:

- Command: `dotnet test Will-Server-master\WillApp.Server.RecoveryTests\WillApp.Server.RecoveryTests.csproj --no-restore --verbosity minimal`
- Result: passed.
- Total: 16 tests.

Added Gate 4A coverage:

- Valid local JWT validation fixture passes.
- Wrong issuer rejected.
- Wrong audience rejected.
- Expired token rejected.
- Unsigned token rejected.
- Invalid signature rejected.
- Token from another realm rejected.
- OIDC/JWKS and HTTPS metadata behavior asserted.
- CORS wildcard credential behavior asserted absent.
- Record-level authorization service and controller guards asserted present.
- Safe error response behavior asserted.
- Frontend security headers asserted.
- Container `no-new-privileges` asserted.

Warnings observed:

- Existing NuGet advisories for `MailKit`, `Npgsql`, and `Refit`.
- Existing nullable and unused variable warnings in legacy code.

Additional verification is recorded in `10_REGRESSION_RESULTS.md` after final Docker and smoke tests.

Live Gate 4A probes:

- Authenticated local API smoke: passed.
- Unauthenticated protected API smoke: returned `401`.
- CORS local origin probe: `http://localhost:5080` received allow-origin and credentials headers.
- CORS unknown origin probe: no allow-origin or credentials headers.
- Frontend header probe: CSP, X-Content-Type-Options, Referrer-Policy, and Permissions-Policy present; HSTS absent on localhost.
