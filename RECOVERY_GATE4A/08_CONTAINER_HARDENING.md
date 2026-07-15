# Container Hardening

Reviewed:

- `docker-compose.recovery.yml`
- `Will-Server-master/Dockerfile.recovery`
- `willapp-client-master/Dockerfile.recovery`
- `willapp-client-master/docker/nginx.conf`

Applied:

- API recovery service now sets `security_opt: no-new-privileges:true`.
- Frontend recovery service now sets `security_opt: no-new-privileges:true`.
- API image already runs as `USER app`.
- Frontend nginx now sends browser security headers.
- HSTS is not forced on localhost.

Preserved:

- Existing pinned base image versions.
- Existing reproducible recovery Docker build.
- Existing health checks.
- Existing exposed local ports.

Not changed:

- Keycloak, Postgres, and Mailpit vendor image runtime users.
- Read-only filesystem settings, because nginx and app runtime write paths need a separate test pass.
- Major base image versions.
- Public deployment settings.

Pending:

- Container vulnerability scan. `docker scout version` timed out in this environment.
