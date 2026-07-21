# Commands Run

The following validations were run against the local recovery source and stack:

- `dotnet test Will-Server-master/WillApp.Server.sln --no-restore`
- `dotnet build Will-Server-master/WillApp.Server/WillApp.Server.csproj --no-restore`
- `dotnet build willapp-client-master/WillApp.Client/WillApp.Client.csproj --no-restore -c Release -p:DefineConstants=RECOVERY_LOCAL`
- `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml config --quiet`
- `docker compose ... build api frontend`
- `docker compose ... up -d --force-recreate`
- `docker compose ... ps`
- `GET http://localhost:5081/readyz`
- authenticated and unauthenticated lookup API smoke checks
- recovery configuration and local-request isolation scan
- isolated visible Edge browser harness against `localhost`

Commands used only local recovery assets and the existing recovery `.env` file. Password values and tokens were consumed by the smoke checks but never printed or committed.
