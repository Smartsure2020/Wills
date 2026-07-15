# Commands Run

Branching:

- `git status --short --branch`
- `git log -3 --oneline`
- `git switch -c recovery/gate-4a-security-foundation`

Inventory:

- `rg` and `Get-Content` inspections across server controllers, data access, security, Docker, nginx, tests, and recovery docs.
- Secret/config/logging scans with `rg`.

Advisory scans:

- `dotnet list Will-Server-master\WillApp.Server\WillApp.Server.csproj package --vulnerable --include-transitive`
- `dotnet list willapp-client-master\WillApp.Client\WillApp.Client.csproj package --vulnerable --include-transitive`
- `npm.cmd audit --json`
- `docker scout version`, timed out.

Tests run so far:

- `dotnet test Will-Server-master\WillApp.Server.RecoveryTests\WillApp.Server.RecoveryTests.csproj --no-restore --verbosity minimal`, passed 16 tests.

Final verification commands:

- `dotnet test Will-Server-master\WillApp.Server.RecoveryTests\WillApp.Server.RecoveryTests.csproj --no-restore --verbosity minimal`, passed 16 tests.
- `dotnet build Will-Server-master\WillApp.Server.sln --no-restore`, passed.
- `dotnet build willapp-client-master\WillApp.Client.sln /p:DefineConstants=RECOVERY_LOCAL --no-restore`, passed.
- Client test-script check: no npm test script exists.
- `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml build`, produced fresh API/frontend images but the command hit the 10-minute shell timeout.
- `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml up -d --force-recreate api frontend`, passed.
- `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml ps`, all six containers healthy.
- API/frontend image-id comparison, both recreated containers use rebuilt images.
- Final API-only rebuild after the last upload authorization guard: `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml build api`, passed.
- Final API-only recreate: `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml up -d --force-recreate api`, passed.
- Final API image-id comparison: recreated API container uses the final rebuilt image.
- Authenticated API smoke against `readyz`, current account, users, customers, templates, and flows, passed.
- Final post-recreate authenticated API smoke against `readyz`, current account, and customers, passed.
- Unauthenticated API smoke against `/api/Account/current`, returned `401`.
- Live CORS allow/deny probes, passed.
- Frontend security-header probe, passed.
- Runtime external-isolation log scan, passed with 0 matches before and after final API recreate.
- Browser automation availability check through Node REPL, unavailable because local Playwright import hit a runtime permission error.
