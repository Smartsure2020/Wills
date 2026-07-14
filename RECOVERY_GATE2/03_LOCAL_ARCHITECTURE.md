# Local Recovery Architecture

```mermaid
flowchart LR
  Browser["Local browser"] --> Frontend["frontend :5080"]
  Browser --> Keycloak["keycloak :8081"]
  Browser --> MailpitUI["mailpit UI :8025"]
  Browser --> API["api :5081"]
  Frontend --> API
  Frontend --> Keycloak
  API --> AppDb["postgres-app internal 5432"]
  API --> MailpitSMTP["mailpit SMTP internal 1025"]
  Keycloak --> KeycloakDb["postgres-keycloak internal 5432"]
```

## Services

| Service | Image/build | Host port | Internal port | State |
| --- | --- | ---: | ---: | --- |
| `frontend` | `willapp-recovery-frontend` | `5080` | `80` | Functional static Blazor host |
| `api` | `willapp-recovery-api` | `5081` | `8080` | Starts and `/readyz` responds |
| `keycloak` | `quay.io/keycloak/keycloak:26.3.1` | `8081` | `8080` | Development bootstrap only |
| `mailpit` | `axllent/mailpit:v1.27.8` | `8025`, `1025` | `8025`, `1025` | Functional local capture |
| `postgres-app` | `postgres:16.9-alpine3.22` | none | `5432` | Healthy, no app schema |
| `postgres-keycloak` | `postgres:16.9-alpine3.22` | none | `5432` | Healthy, Keycloak schema only |

## Networks

- `willapp-recovery_recovery-browser`: browser-facing services.
- `willapp-recovery_recovery-internal`: internal-only service traffic.

## Volumes

- `willapp-recovery_postgres_app_data`
- `willapp-recovery_postgres_keycloak_data`

## Scaffold-Only Components

- Application DB has no schema or seed data.
- Keycloak has no application realm.
- identity-manager is deliberately unavailable locally.
- S3 and SES are not implemented.
