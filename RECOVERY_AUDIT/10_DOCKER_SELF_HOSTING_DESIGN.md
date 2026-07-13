# Docker Self-Hosting Design

This is a design only. No deployment was performed.

## Proposed Hostnames

| Hostname | Route |
| --- | --- |
| `wills.example.co.za` | Blazor WASM frontend |
| `api.wills.example.co.za` | ASP.NET Core API |
| `auth.wills.example.co.za` | Keycloak |

## Services

- `proxy`: Caddy or Traefik reverse proxy with TLS.
- `frontend`: Nginx serving published Blazor WASM.
- `api`: ASP.NET Core API.
- `keycloak`: Keycloak.
- `postgres-app`: PostgreSQL for app data.
- `postgres-keycloak`: separate PostgreSQL database or logically isolated database/schema for Keycloak.
- `backup`: scheduled database backups to company-controlled storage.
- External managed services for first recovery: AWS S3 and SES.

## Port Exposure

Only proxy exposes public ports 80 and 443. Internal service ports stay on the Docker network:

- frontend: 80 internal.
- api: 8080 internal.
- keycloak: 8080 internal.
- PostgreSQL: internal only.

## Reverse Proxy Routes

- `wills.example.co.za/*` -> frontend.
- `api.wills.example.co.za/*` -> API.
- `auth.wills.example.co.za/*` -> Keycloak.

## TLS

Use ACME certificates via Caddy/Traefik. Staging and production must use separate hostnames and separate Keycloak realms/clients.

## Health Checks

- API: `/readyz`, extended later to include DB and external dependency health.
- Frontend: static root fetch.
- Keycloak: health endpoint enabled.
- PostgreSQL: `pg_isready`.

## Secrets

Inject secrets through host/container secret store or environment files excluded from Git. Do not bake credentials into images.

## Backups And Restore

- Nightly PostgreSQL logical backups for app and Keycloak DBs.
- Periodic restore drills into staging.
- S3 bucket versioning and lifecycle retention.
- Keep deployment rollback to previous image tag and database backup point.

## Staging/Production Separation

Use separate:

- Hostnames.
- PostgreSQL databases.
- Keycloak realms/clients.
- S3 buckets/prefixes.
- SES identities or sender restrictions.
- Secrets.

## Current Dockerfile Concerns

- Client Dockerfile installs .NET SDK manually in a Node image; prefer official SDK image or pinned base image strategy.
- API Dockerfile runs `apt-get update` but not a full pinned patch strategy.
- No Docker Compose file, healthchecks, backup service, secret injection, or reverse proxy configuration is supplied.

