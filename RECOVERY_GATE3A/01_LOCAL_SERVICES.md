# Local Services

Docker Compose file: `docker-compose.recovery.yml`
Environment file: `.env.recovery.local` (ignored, local only)

Validated services:

- Frontend: `http://localhost:5080/` returned HTTP 200.
- API ready check: `http://localhost:5081/readyz` returned HTTP 200.
- Keycloak realm: `http://localhost:8081/realms/elevate-protector` returned HTTP 200.
- Mailpit: `http://localhost:8025/` returned HTTP 200.

Running recovery containers were healthy after system restart:

- `willapp-recovery-api-1`
- `willapp-recovery-frontend-1`
- `willapp-recovery-keycloak-1`
- `willapp-recovery-mailpit-1`
- `willapp-recovery-postgres-app-1`
- `willapp-recovery-postgres-keycloak-1`

