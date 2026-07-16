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

Interrupted/timed-out commands:

- Docker Scout CVE scans timed out.
- Frontend Docker build command timed out after image creation; image ID and container recreate confirm the rebuilt image was produced.
