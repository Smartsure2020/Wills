# Staging Configuration Design

Do not use production hostnames.

Proposed staging shape:

- frontend hostname: `staging-wills.local.elevate` or a private DNS equivalent;
- API hostname: `staging-wills-api.local.elevate`;
- Keycloak hostname: `staging-wills-auth.local.elevate`;
- TLS terminated at a reverse proxy with HTTPS-only browser access;
- CORS allow-list set to the exact staging frontend origin only;
- Keycloak staging realm/client separate from recovery and production;
- staging PostgreSQL created empty or from approved migration-only baseline, not historical production data;
- secrets stored outside source control in a secret manager or locked deployment environment;
- document storage replaced with a staging-only provider, not AWS production S3;
- email routed to Mailpit or a restricted test mailbox;
- backups enabled before UAT;
- logs centralised with request IDs and no secrets;
- monitoring covers API health, frontend availability, auth failures, and database availability;
- rollback defined as redeploy previous image and restore previous database backup;
- initial UAT should be behind VPN, IP allow-list, or private network access.
