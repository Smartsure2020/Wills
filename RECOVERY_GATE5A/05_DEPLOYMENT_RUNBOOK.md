# Private Staging Deployment Runbook

Run only after `16_DEPLOYMENT_APPROVAL_GATE.md` is signed and all environment inputs are resolved. This is an adaptation runbook for the future Ubuntu VM; it was not executed in this gate.

Planning target: company-controlled Ubuntu 24.04 LTS VM, 4 vCPU, 8 GB RAM, approximately 120 GB storage. Treat every host, network, access, backup, and administrator value as unresolved until IT confirms it.

1. Confirm the approved server, private DNS, VPN/IP restriction, firewall, TLS, secret manager, backup destination, and rollback owner.
2. Apply host updates, create a dedicated non-root deployment account, enable encrypted storage, and deny inbound traffic except approved VPN/admin paths and proxy ports 80/443.
3. Install the approved Docker Engine/Compose version from the provider's official repository. Record versions.
4. Check out this branch or an approved immutable commit. Do not check out master or a completed recovery branch for deployment.
5. Place secrets through the approved secret manager or locked runtime environment. Do not create a committed `.env` file.
6. Replace only the documented staging-domain placeholders in the approved proxy, Keycloak, and client build configuration. Do not use historical domains.
7. Build or pull only approved pinned images. Record digests and scan results.
8. Start PostgreSQL services first; verify health. Initialize the empty application schema and fresh Keycloak database.
9. Initialize the fresh staging realm/client with exact redirect URIs and no imported users/tokens.
10. Create the synthetic dataset and run cross-user authorization tests.
11. Start API, frontend, reverse proxy, and Mailpit. Verify health endpoints, TLS, security headers, CORS, login, logout, reset-password capture, document authorization, and logs.
12. Enable backups and monitoring; perform one restore/checksum test before UAT.
13. Record the deployment commit, image digests, approvals, and test evidence.

Rollback: stop traffic, redeploy the last approved image set, restore the last known-good staging backup only if required, verify health/auth/authorization, and record the incident. Teardown: revoke secrets, stop the stack, remove staging DNS/certificates, securely destroy volumes and off-host backups according to the approved retention policy, and retain audit evidence.

No step may assume server names, credentials, IPs, domains, registry access, or backup paths that have not been supplied. Do not run this procedure against the local workstation, an external VPS, AWS, or any remote server during package preparation.
