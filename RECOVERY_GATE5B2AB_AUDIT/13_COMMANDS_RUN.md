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

Define once per session and reuse for every `docker compose` invocation below — the recovery
stack has always been run with an explicit env file, never bare:

```powershell
$compose = @(
    "--env-file", ".env.recovery.local",
    "-f", "docker-compose.recovery.yml"
)
```

Do not omit `--env-file .env.recovery.local`. Without it, compose falls back to the
`docker-compose.recovery.yml` defaults (API `8080`, frontend unset, etc.), which do not match
this host's actual local configuration (frontend `5080`, API `5081`, Keycloak `8081` — see
`.env.recovery.local`).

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
# NOT "RECOVERY_DEMO_LOOKUPS_ENABLED" — that key does not exist anywhere in the codebase.
# The actual binding chain is: WILLAPP_RECOVERY_DEMO_LOOKUPS (host/.env)
#   -> Recovery__EnableDemoLookups (docker-compose.recovery.yml:92, ASP.NET env-var convention)
#   -> configuration["Recovery:EnableDemoLookups"] (RecoveryDemoLookupCatalog.cs)
$env:WILLAPP_RECOVERY_DEMO_LOOKUPS = "true"
dotnet run --project Will-Server-master/WillApp.Server/WillApp.Server.csproj --no-build -- --run-bootstrap-only 2>&1 | Tee-Object -FilePath RECOVERY_GATE5B2AB_AUDIT/_run/bootstrap-fresh.log

# Verify seeded template
psql "postgresql://postgres:audit@localhost:55555/wills_fresh" -c `
  "SELECT COUNT(*) FROM checklist_template_item; SELECT sequence_number, action_verb, title FROM checklist_template_item ORDER BY sequence_number LIMIT 5;"
```

Expected: `COUNT(*) = 28`, first five rows match the seed.

Upgrade probe from pre-Claude (`8c7d214`):

Do **not** `git checkout 8c7d214 -- .../DataAccess` into the active audit working tree — that
produces a mixed-version source tree (pre-Claude `DataAccess` alongside audit-branch everything
else) and is unsafe to build with `--no-build`, since nothing guarantees the last `--no-build`
artifact actually corresponds to the checked-out mix. Use a separate worktree for the pre-Claude
baseline instead:

```powershell
git worktree add C:\Users\renault\Documents\AI\WILLAPP-PRECLAUDE 8c7d214
```

```powershell
# Build and bootstrap the baseline from the worktree, against the disposable DB
dotnet build C:\Users\renault\Documents\AI\WILLAPP-PRECLAUDE\Will-Server-master\WillApp.Server.sln -c Debug
$env:WILLAPP_APP_DB_CONNECTION = "Host=localhost;Port=55555;Database=wills_upgrade;Username=postgres;Password=audit"
dotnet run --project C:\Users\renault\Documents\AI\WILLAPP-PRECLAUDE\Will-Server-master\WillApp.Server\WillApp.Server.csproj -- --run-bootstrap-only

# Then, from the audit branch (this working tree, unmodified), re-run bootstrap on the SAME DB
dotnet run --project Will-Server-master/WillApp.Server/WillApp.Server.csproj --no-build -- --run-bootstrap-only
```

Both runs should succeed; the second must not error on existing columns/tables, proving the
upgrade path is idempotent. Remove the worktree when done:

```powershell
git worktree remove C:\Users\renault\Documents\AI\WILLAPP-PRECLAUDE
```

### B.6 — Cleanup

```powershell
docker rm -f wills-audit-pg
Remove-Item Env:WILLAPP_APP_DB_CONNECTION
Remove-Item Env:ASPNETCORE_ENVIRONMENT
Remove-Item Env:WILLAPP_RECOVERY_DEMO_LOOKUPS
```

### B.7 — Docker Compose render + up

```powershell
docker compose @compose config --quiet
docker compose @compose up -d --build --force-recreate
docker compose @compose ps
Start-Sleep -Seconds 20
docker compose @compose ps
```

All six services should read `Up (healthy)`. Read the actual published host ports from this
`ps` output — do not assume; this host's `.env.recovery.local` maps frontend to `5080`, API to
`5081`, Keycloak to `8081`, but any override in that file wins.

### B.8 — Authenticated smoke checks

Obtain a bearer token from Keycloak (see `RECOVERY_GATE5B2B/09_BROWSER_ACCEPTANCE.md`). Use the
API's actual published host port from `docker compose @compose ps` (Section B.7) — do not assume
`8080`; that is the container-internal port, not the host-mapped one (`.env.recovery.local` maps
it to `5081` on this host). Set it once:

```powershell
$apiPort = (docker compose @compose port api 8080).Split(':')[-1]   # confirm against `ps` output
$T = "<token>"

# Lookup smoke
Invoke-RestMethod -Headers @{Authorization="Bearer $T"} "http://localhost:$apiPort/api/lookups/countries"

# Will intake draft/review/submit
$draft = Invoke-RestMethod -Headers @{Authorization="Bearer $T";'Content-Type'='application/json'} `
  -Method POST "http://localhost:$apiPort/api/intake/draft" -Body (Get-Content -Raw RECOVERY_GATE5B2B/samples/intake-min.json)
# ... (see the walkthrough for full body)

# Estate matter creation
$matter = Invoke-RestMethod -Headers @{Authorization="Bearer $T";'Content-Type'='application/json'} `
  -Method POST "http://localhost:$apiPort/api/estate/create" -Body ("{`"customerId`":$($draft.customerId)}")

# Verify 28 items
$detail = Invoke-RestMethod -Headers @{Authorization="Bearer $T"} "http://localhost:$apiPort/api/estate/$($matter.id)"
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
docker compose @compose exec api sh -c "netstat -an | grep -v '127.0.0.1' | grep -v ':5432' | grep -v ':8080' | grep ESTABLISHED"
```

(`:8080` here is the container's own listen port — `ASPNETCORE_URLS` inside the container — not
the host-mapped API port; that part of the original filter was correct as-is.)

Any surprise line is a finding.

### B.11 — Browser acceptance

Follow `RECOVERY_GATE5B2AB_AUDIT/11_BROWSER_ACCEPTANCE.md`. Screenshot the exact-28-item Estate
Matter detail, the "To Do" (with space) badge, the "In the deceased's name" note, and the
progress badge showing `Not Applicable: N` counted separately from the percent.

### B.12 — Record actual results

Each of the above should have its output archived under
`RECOVERY_GATE5B2AB_AUDIT/_run/` (git-ignored) and its summary line entered in
`RECOVERY_GATE5B2AB_AUDIT/10_TEST_AND_BUILD_RESULTS.md`.
