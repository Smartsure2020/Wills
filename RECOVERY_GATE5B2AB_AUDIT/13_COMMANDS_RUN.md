# 13 — Commands Run (and Part K Host Runbook)

## Section A — Commands actually executed by the audit

These ran successfully inside the audit environment:

```bash
# Repository state discovery
git status
git branch -a
git log --oneline -25
git diff --stat db4996a..HEAD
git diff --stat 8c7d214..HEAD

# Safety preservation of dirty tree
mkdir -p outputs/safety
git diff > outputs/safety/pre-audit-tracked.diff
cp GATE_5B2B_BRIEF.md outputs/safety/
cp RECOVERY_GATE5B2B/BROWSER_ACCEPTANCE_WALKTHROUGH.md outputs/safety/

# .gitignore verification after adding workbook + agent-state entries
git check-ignore -v "Database - Required Fields & Flow.xlsx" \
                    "Estate Fees Calculator - Presenting Tool.xlsx" \
                    "Executor Checklist - To wind up an Estate.xlsx" \
                    ".claude/settings.local.json"

# Audit branch cut
git checkout -b recovery/gate-5b2ab-conformance-audit

# Workbook content extraction (openpyxl) — extracts saved to outputs/workbook_extracts.md
```

`outputs/workbook_extracts.md` is the authoritative source-cell text used to build the
traceability matrices in `04_GATE5B2A_TRACEABILITY.md` and `05_GATE5B2B_TRACEABILITY.md`.

## Section B — Part K host runbook (operator to execute on the Windows / .NET / Docker host)

All commands assume `cwd = C:\Users\renault\Documents\AI\WILLAPP` unless noted.

### B.1 — Confirm audit branch and clean tree state

```powershell
git branch --show-current              # -> recovery/gate-5b2ab-conformance-audit
git status --short                     # only audit-committed changes + the two untracked docs
```

### B.2 — Full server build

```powershell
dotnet build Will-Server-master/WillApp.Server.sln -c Debug 2>&1 | Tee-Object -FilePath RECOVERY_GATE5B2AB_AUDIT/_run/server-build.log
```

Categorize warnings against the pre-audit baseline (`git checkout e34186e -- .; dotnet build
...; git checkout recovery/gate-5b2ab-conformance-audit -- .`). Record the diff in
`RECOVERY_GATE5B2AB_AUDIT/_run/warning-diff.md`.

### B.3 — Full client build

```powershell
dotnet build willapp-client-master/WillApp.Client.sln -c Debug `
  -p:DefineConstants=RECOVERY_LOCAL `
  2>&1 | Tee-Object -FilePath RECOVERY_GATE5B2AB_AUDIT/_run/client-build.log
```

### B.4 — Recovery tests

```powershell
dotnet test Will-Server-master/WillApp.Server.RecoveryTests/WillApp.Server.RecoveryTests.csproj `
  --logger "console;verbosity=normal" `
  2>&1 | Tee-Object -FilePath RECOVERY_GATE5B2AB_AUDIT/_run/tests.log
```

Confirm the following new tests appear in the passed set:

- `RecoveryGate5B2BTests.ChecklistItemStatusTextMapsEnumNamesToApprovedDisplayLabels`
- `RecoveryGate5B2BTests.ChecklistTemplateGuardClassExistsBesideTheDocumentedPromise`
- `RecoveryGate5B2BTests.ChecklistTemplateSeedNotesMatchApprovedPromptWording` (8 InlineData
  cases)

### B.5 — Disposable database migration probes

Run against a scratch Postgres 16 container so nothing shared is touched.

```powershell
docker run --rm -d --name wills-audit-pg -e POSTGRES_PASSWORD=audit -p 55555:5432 postgres:16
Start-Sleep -Seconds 4

# Fresh path: EnsureCreatedAsync + both migrations + seeds
$env:WILLAPP_APP_DB_CONNECTION = "Host=localhost;Port=55555;Database=wills_fresh;Username=postgres;Password=audit"
$env:ASPNETCORE_ENVIRONMENT = "Recovery"
$env:WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID = "audit-admin"
$env:RECOVERY_DEMO_LOOKUPS_ENABLED = "true"
dotnet run --project Will-Server-master/WillApp.Server/WillApp.Server.csproj --no-build -- --run-bootstrap-only 2>&1 | Tee-Object -FilePath RECOVERY_GATE5B2AB_AUDIT/_run/bootstrap-fresh.log

# Verify seeded template
psql "postgresql://postgres:audit@localhost:55555/wills_fresh" -c `
  "SELECT COUNT(*) FROM checklist_template_item; SELECT sequence_number, action_verb, title FROM checklist_template_item ORDER BY sequence_number LIMIT 5;"
```

Expected: `COUNT(*) = 28`, first five rows match the seed.

Upgrade probe from pre-Claude (`8c7d214`):

```powershell
git checkout 8c7d214 -- Will-Server-master/WillApp.Server/DataAccess
# Bring up bootstrap against a database renamed wills_upgrade
$env:WILLAPP_APP_DB_CONNECTION = "Host=localhost;Port=55555;Database=wills_upgrade;Username=postgres;Password=audit"
dotnet run --project Will-Server-master/WillApp.Server/WillApp.Server.csproj --no-build -- --run-bootstrap-only
# Then switch back to audit branch and re-run bootstrap on the same DB
git checkout recovery/gate-5b2ab-conformance-audit -- Will-Server-master/WillApp.Server/DataAccess
dotnet run --project Will-Server-master/WillApp.Server/WillApp.Server.csproj --no-build -- --run-bootstrap-only
```

Both runs should succeed; the second must not error on existing columns/tables.

### B.6 — Cleanup

```powershell
docker rm -f wills-audit-pg
Remove-Item Env:WILLAPP_APP_DB_CONNECTION
Remove-Item Env:ASPNETCORE_ENVIRONMENT
Remove-Item Env:RECOVERY_DEMO_LOOKUPS_ENABLED
```

### B.7 — Docker Compose render + up

```powershell
docker compose -f docker-compose.recovery.yml config > RECOVERY_GATE5B2AB_AUDIT/_run/compose-render.yml
docker compose -f docker-compose.recovery.yml up -d
docker compose -f docker-compose.recovery.yml ps
Start-Sleep -Seconds 20
docker compose -f docker-compose.recovery.yml ps
```

All six services should read `Up (healthy)`.

### B.8 — Authenticated smoke checks

Obtain a bearer token from Keycloak (see `RECOVERY_GATE5B2B/09_BROWSER_ACCEPTANCE.md`). Then:

```powershell
$T = "<token>"

# Lookup smoke
Invoke-RestMethod -Headers @{Authorization="Bearer $T"} http://localhost:8080/api/lookups/countries

# Will intake draft/review/submit
$draft = Invoke-RestMethod -Headers @{Authorization="Bearer $T";'Content-Type'='application/json'} `
  -Method POST http://localhost:8080/api/intake/draft -Body (Get-Content -Raw RECOVERY_GATE5B2B/samples/intake-min.json)
# ... (see the walkthrough for full body)

# Estate matter creation
$matter = Invoke-RestMethod -Headers @{Authorization="Bearer $T";'Content-Type'='application/json'} `
  -Method POST http://localhost:8080/api/estate/create -Body ("{`"customerId`":$($draft.customerId)}")

# Verify 28 items
$detail = Invoke-RestMethod -Headers @{Authorization="Bearer $T"} http://localhost:8080/api/estate/$($matter.id)
$detail.items.Count             # -> 28
$detail.items[0].statusText     # -> "To Do"    (fix D2 verification)
$detail.items[4].note           # -> "In the deceased's name" (fix D1 verification)
```

### B.9 — Cross-user negative

Log into Keycloak as a second recovery user, get their token, and repeat the `GET /api/intake/{id}`
and `GET /api/estate/{id}` calls. Both must return HTTP 403.

### B.10 — External endpoint scan

From the host, confirm the API container is not hitting external endpoints during idle:

```powershell
docker exec -it wills-api sh -c "netstat -an | grep -v '127.0.0.1' | grep -v ':5432' | grep -v ':8080' | grep ESTABLISHED"
```

Any surprise line is a finding.

### B.11 — Browser acceptance

Follow `RECOVERY_GATE5B2AB_AUDIT/11_BROWSER_ACCEPTANCE.md`. Screenshot the exact-28-item Estate
Matter detail, the "To Do" (with space) badge, the "In the deceased's name" note, and the
progress badge showing `Not Applicable: N` counted separately from the percent.

### B.12 — Record actual results

Each of the above should have its output archived under
`RECOVERY_GATE5B2AB_AUDIT/_run/` (git-ignored) and its summary line entered in
`RECOVERY_GATE5B2AB_AUDIT/10_TEST_AND_BUILD_RESULTS.md`.
