# Container Build Results

## Compose Validation

`docker compose -f docker-compose.recovery.yml config` passed.

## Local Compile Checks

| Command | Result |
| --- | --- |
| `dotnet build .\WillApp.Server.sln -c Release --no-restore` | Passed with known MailKit/Npgsql vulnerability warnings |
| `dotnet restore .\WillApp.Client.sln --locked-mode` | Passed; refreshed stale local restore assets without lock-file drift |
| `dotnet build .\WillApp.Client.sln -c Release --no-restore /p:DefineConstants=RECOVERY_LOCAL` | Passed with existing warnings |

The first frontend build attempt failed because stale local `obj` assets referenced `Microsoft.NET.Sdk.WebAssembly.Pack 10.0.9`. The committed lock file did not drift. A locked restore refreshed local assets back to the .NET 8 baseline.

## Docker Builds

| Service | Result |
| --- | --- |
| `api` | Built `willapp-recovery-api:latest` |
| `frontend` | Built `willapp-recovery-frontend:latest` |
| `postgres-app` | Pulled `postgres:16.9-alpine3.22` |
| `postgres-keycloak` | Pulled `postgres:16.9-alpine3.22` |
| `keycloak` | Pulled `quay.io/keycloak/keycloak:26.3.1` |
| `mailpit` | Pulled `axllent/mailpit:v1.27.8` |
