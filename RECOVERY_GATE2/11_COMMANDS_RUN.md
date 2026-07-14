# Commands Run

Representative Gate 2 commands:

| Command | Purpose | Result |
| --- | --- | --- |
| `git restore --source db4996a -- willapp-client-master/WillApp.Client/packages.lock.json` | Remove local .NET 10 lock drift | Passed |
| `dotnet --version` from client folder | Confirm SDK | `8.0.422` |
| `git switch -c recovery/gate-2-local-infrastructure` | Create Gate 2 branch | Passed |
| `docker --version` | Docker CLI preflight | `29.6.1` |
| `docker compose version` | Compose preflight | `v5.3.0` |
| `docker info` | Daemon preflight | Passed after starting Docker Desktop |
| `Get-PSDrive -PSProvider FileSystem` | Disk preflight | Passed |
| `Get-NetTCPConnection` | Port preflight | Found existing listeners on `3000` and `5000` |
| `docker compose -f docker-compose.recovery.yml config` | Validate Compose | Passed |
| `dotnet build .\WillApp.Server.sln -c Release --no-restore` | API compile check | Passed |
| `dotnet restore .\WillApp.Client.sln --locked-mode` | Refresh stale local restore assets | Passed |
| `dotnet build .\WillApp.Client.sln -c Release --no-restore /p:DefineConstants=RECOVERY_LOCAL` | Frontend recovery compile check | Passed |
| `docker compose -f docker-compose.recovery.yml build --progress plain api` | Build API image | Passed |
| `docker compose -f docker-compose.recovery.yml build --progress plain frontend` | Build frontend image | Passed |
| `docker compose -f docker-compose.recovery.yml up -d` | Start stack | Passed |
| `docker compose -f docker-compose.recovery.yml ps` | Capture runtime state | Passed |
| `Invoke-WebRequest` local URLs | Smoke tests | Passed after Keycloak boot |
| `docker compose -f docker-compose.recovery.yml logs` | Startup and egress review | Passed |
| `docker exec ... psql` | Check app schema / Keycloak app realm | Passed |
| `docker compose -f docker-compose.recovery.yml down` | Controlled shutdown | Passed |
| `docker compose -f docker-compose.recovery.yml up -d` | Restart test | Passed |
| `git check-ignore -v .env.recovery.local` | Confirm local env file ignored | Passed |

No migrations, schema scripts, customer actions, document uploads, production service calls, `npm audit fix`, or package upgrades were run.
