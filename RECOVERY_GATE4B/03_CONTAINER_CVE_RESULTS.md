# Container CVE Results

Configured recovery images:

| Service | Image |
|---|---|
| API | `willapp-recovery-api` |
| Frontend | `willapp-recovery-frontend` |
| Keycloak | `quay.io/keycloak/keycloak:26.3.1` |
| App PostgreSQL | `postgres:16.9-alpine3.22` |
| Keycloak PostgreSQL | `postgres:16.9-alpine3.22` |
| Mailpit | `axllent/mailpit:v1.27.8` |

Docker Scout availability:

- `docker scout version` succeeded.
- `docker scout cves willapp-recovery-api --only-severity critical,high` timed out.
- `docker scout quickview willapp-recovery-api` also timed out.

Result:

- Container CVE scan is not complete.
- This blocks calling the branch a fully proven staging candidate.
- Re-run with Docker Scout, Trivy, or Grype before public staging.
