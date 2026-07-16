# Remaining Blockers

1. Hosting/server, private network, domain/DNS, TLS, firewall, secrets, backup, monitoring, administrator, and rollback inputs are unresolved.
2. No private staging domain has been approved; placeholders must not be replaced with historical domains.
3. The current client recovery build uses localhost OIDC/API endpoints and needs an approved private-staging build configuration before deployment.
4. The current recovery storage service deliberately disables document content storage; a staging-only adapter and tests are required before document UAT.
5. Compose/runtime, 21-test, server-build, and client-build validation must be completed in an approved local environment.
6. Critical/high container CVEs and AutoMapper 12.0.1 remain public-staging/production blockers.
