# Container Runtime Results

## Final Status

| Service | Health | Published ports |
| --- | --- | --- |
| `frontend` | healthy | `5080->80` |
| `api` | healthy | `5081->8080` |
| `keycloak` | healthy after slower boot | `8081->8080` |
| `mailpit` | healthy | `1025->1025`, `8025->8025` |
| `postgres-app` | healthy | none, internal `5432` only |
| `postgres-keycloak` | healthy | none, internal `5432` only |

## Restart Test

Performed:

```powershell
docker compose -f docker-compose.recovery.yml down
docker compose -f docker-compose.recovery.yml up -d
```

The stack restarted successfully without deleting volumes.

For an explicitly approved full disposable reset:

```powershell
docker compose -f docker-compose.recovery.yml down -v
```

This command was documented only; it was not run.
