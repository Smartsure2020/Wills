# 22 — Commands Run

Chronological summary of every meaningfully distinct command executed during this gate.
Credentials/tokens redacted.

## Setup

```bash
sha256sum "...\WILLAPP-RECOVERY-ASSETS\management-requirements\Estate Fees Calculator - Presenting Tool.xlsx"
git log --oneline -1 18e7511
dotnet test WillApp.Server.RecoveryTests/... --list-tests | grep -c "^    WillApp"   # 162 baseline
```

`EnterWorktree` → `git checkout -b recovery/gate-5b2c-calculator-workbook-parity 18e7511`

## Constant extraction (Excel COM, read-only, temp copy)

```powershell
# extract_data_constants.ps1 — copies workbook to %TEMP%, opens read-only, dumps Data-sheet
# constants and the plan/conveyance tables, closes without saving, deletes the temp copy.
powershell -File extract_data_constants.ps1
```

## Implementation build/test loop

```bash
dotnet build WillApp.Server/WillApp.Server.csproj                              # 0 errors, each checkpoint
dotnet build WillApp.Client/WillApp.Client.csproj                              # 0 errors
dotnet build WillApp.Server.RecoveryTests/WillApp.Server.RecoveryTests.csproj  # 0 errors
dotnet build WillApp.Server.CalculatorParityCli/...csproj                     # 0 errors
dotnet test WillApp.Server.RecoveryTests/...csproj                            # 212 passed, 0 failed
```

## Excel-COM parity harness

```powershell
powershell -File RECOVERY_GATE5B2C/excel_com_parity_harness.ps1
# → builds the parity CLI, runs 12 scenarios, 648 comparisons, 647 pass / 1 documented non-defect
```

## Database migration verification (disposable Postgres)

```powershell
docker run --rm -d --name wills-gate5b2c-pg -e POSTGRES_PASSWORD=gate5b2c -p 55557:5432 postgres:16
# fresh bootstrap
$env:WILLAPP_DB_CONNECTION = "Host=localhost;Port=55557;Database=wills_gate5b2c_fresh;Username=postgres;Password=gate5b2c"
$env:ASPNETCORE_ENVIRONMENT = "Recovery"; $env:ASPNETCORE_URLS = "http://localhost:5099"
Start-Process dotnet -ArgumentList "Will-Server-master/WillApp.Server/bin/Debug/net8.0/WillApp.Server.dll" ...
Invoke-WebRequest http://localhost:5099/readyz -UseBasicParsing   # 200
docker exec wills-gate5b2c-pg psql -U postgres -d wills_gate5b2c_fresh -c "SELECT ... FROM estate_calculator_ruleset;"
taskkill /F /PID <pid>
# idempotent re-run against the SAME database
$env:ASPNETCORE_URLS = "http://localhost:5098"
Start-Process dotnet -ArgumentList "Will-Server-master/WillApp.Server/bin/Debug/net8.0/WillApp.Server.dll" ...
Invoke-WebRequest http://localhost:5098/readyz -UseBasicParsing   # 200
docker exec wills-gate5b2c-pg psql ... -c "SELECT COUNT(*) FROM estate_calculator_ruleset;"   # still 1
taskkill /F /PID <pid>
docker rm -f wills-gate5b2c-pg
```

## Browser / deployment acceptance (isolated Docker Compose project)

```powershell
cp .env.recovery.local .env.gate5b2c.local
# sed overrides: WILLAPP_FRONTEND_PORT=5090, WILLAPP_API_PORT=5091, WILLAPP_APP_DB_NAME=willapp_gate5b2c,
# WILLAPP_KEYCLOAK_INTERNAL_AUTHORITY/METADATA_ADDRESS → host.docker.internal:8081 (reuse shared Keycloak),
# WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID=<gate5b2c-test-user Keycloak ID>

docker compose -p willapp-gate5b2c --env-file .env.gate5b2c.local -f docker-compose.recovery.yml \
  up -d --build postgres-app mailpit api
docker compose -p willapp-gate5b2c --env-file .env.gate5b2c.local -f docker-compose.recovery.yml \
  up -d --build --no-deps frontend

# Keycloak admin API — create a dedicated test user in the shared elevate-protector realm
curl -X POST http://localhost:8081/realms/master/protocol/openid-connect/token -d grant_type=password ...
curl -X POST http://localhost:8081/admin/realms/elevate-protector/users -d '{"username":"gate5b2c-test-user", ...}'

# Password grant against the shared Keycloak, elevate-web client
curl -X POST http://localhost:8081/realms/elevate-protector/protocol/openid-connect/token \
  -d grant_type=password -d client_id=elevate-web -d username=gate5b2c-test-user -d password=...

curl -X POST http://localhost:5091/api/EstateCalculator/Calculate  -H "Authorization: Bearer $TOKEN" ...  # 200
curl -X POST http://localhost:5091/api/EstateCalculator/Save      -H "Authorization: Bearer $TOKEN" ...  # 200
curl http://localhost:5091/api/EstateCalculator/Get?snapshotId=1  -H "Authorization: Bearer $TOKEN"      # 200
curl http://localhost:5091/api/EstateCalculator/List?customerId=2 -H "Authorization: Bearer $TOKEN"      # 200

curl http://localhost:5090/                          # 200
curl http://localhost:5090/estate/calculator          # 200
curl http://localhost:5090/_framework/WillApp.Client.wasm  # 200

# Cleanup
docker compose -p willapp-gate5b2c --env-file .env.gate5b2c.local -f docker-compose.recovery.yml down -v
curl -X DELETE http://localhost:8081/admin/realms/elevate-protector/users/<gate5b2c-test-user-id> ...  # 204
rm .env.gate5b2c.local
docker ps --filter name=willapp-recovery   # confirmed shared stack still running, unmodified
```

## Notable correction made mid-run

A local `dotnet build` of `WillApp.Client.csproj` regenerated `packages.lock.json` to match this
host's installed SDK (`8.0.29`), one patch ahead of the version pinned in `Dockerfile.recovery`'s
base image (`8.0.28`), which broke the frontend's `--locked-mode` Docker restore. Reverted
`packages.lock.json` with `git checkout -- willapp-client-master/WillApp.Client/packages.lock.json`
before rebuilding — an unrelated environment artifact, not a deliberate dependency change (see
`21_FILES_CHANGED.md`).
