# Remaining Blockers

1. The preferred target is an internally hosted company-controlled Ubuntu 24.04 LTS VM, with 4 vCPU, 8 GB RAM, and approximately 120 GB as planning baselines only. VM IP, hostname, private network, domain/DNS, TLS, firewall, VPN, secrets, backup location, monitoring, administrator, and rollback inputs are unresolved.
2. No private staging domain has been approved; placeholders must not be replaced with historical domains.
3. The current client recovery build uses localhost OIDC/API endpoints and needs an approved private-staging build configuration before deployment.
4. The current recovery storage service deliberately disables document content storage; a staging-only adapter and tests are required before document UAT.
5. The staging package Compose render is locally validated; VM runtime validation, 21-test/server-build/client-build execution for the staging target, and deployment approval remain pending.
6. Critical/high container CVEs and AutoMapper 12.0.1 remain public-staging/production blockers.
