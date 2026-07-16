# Commands Run

Representative verification commands:

- `dotnet restore Will-Server-master\WillApp.Server.sln --force-evaluate`
- `dotnet restore willapp-client-master\WillApp.Client.sln --force-evaluate`
- `dotnet build Will-Server-master\WillApp.Server.sln --no-restore`
- `dotnet test Will-Server-master\WillApp.Server.RecoveryTests\WillApp.Server.RecoveryTests.csproj --no-restore --verbosity minimal`
- `dotnet build willapp-client-master\WillApp.Client.sln /p:DefineConstants=RECOVERY_LOCAL --no-restore`
- `dotnet list ... package --vulnerable --include-transitive`
- `npm.cmd audit --audit-level=moderate`
- `npm.cmd audit fix`
- `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml build api`
- `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml build frontend`
- `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml up -d --force-recreate api frontend`
- `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml ps`
- local authenticated API smoke through Keycloak token endpoint
- CORS allow/deny smoke
- frontend security-header smoke
- external-isolation log scan
- reviewed Docker Scout reports from `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\container-scans\gate4b`
- `docker inspect ... --format '{{.Name}} {{.Config.Image}} {{.Image}}'`

Final closure rerun:

- `dotnet test .\Will-Server-master\WillApp.Server.RecoveryTests\WillApp.Server.RecoveryTests.csproj --no-restore --verbosity minimal`
- `dotnet build .\Will-Server-master\WillApp.Server.sln --no-restore --verbosity minimal`
- `dotnet build .\willapp-client-master\WillApp.Client.sln --no-restore --verbosity minimal /p:DefineConstants=RECOVERY_LOCAL`
- `docker compose --env-file .\.env.recovery.local -f .\docker-compose.recovery.yml up -d`
- `docker compose --env-file .\.env.recovery.local -f .\docker-compose.recovery.yml ps`
- local Keycloak token smoke for `juan-paul`
- authenticated `/api/Account/current` smoke
- unauthenticated protected API smoke
- CORS allow/deny smoke
- rendered-compose external-isolation review

Notes:

- After the system restart, Docker Desktop had to be started again.
- A compose start without `--env-file .env.recovery.local` exposed local database password drift; the local recovery database roles were realigned to the ignored env file and the stack was restarted using the documented env-file command.
- Docker Scout scans are now complete and recorded in `03_CONTAINER_CVE_RESULTS.md`.
