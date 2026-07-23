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

Two more assumed-wrong details, confirmed against source before writing this:

- The connection-string variable is **`WILLAPP_DB_CONNECTION`**, not `WILLAPP_APP_DB_CONNECTION`.
  `WILLAPP_APP_DB_NAME`/`_USER`/`_PASSWORD` (plural "APP") only feed the *compose-rendered*
  connection string (`docker-compose.recovery.yml:85`); the app itself reads the connection
  string from `ConnectionStringProvider.cs:7` via `Environment.GetEnvironmentVariable
  ("WILLAPP_DB_CONNECTION")`. Setting `WILLAPP_APP_DB_CONNECTION` has no effect at all — the app
  silently falls back to its `_local` default (`Host=localhost; Database=dev_will; ...`),
  which does not exist, so this reads as a connection failure that looks unrelated to the real
  cause.
- **`--run-bootstrap-only` is not a real flag.** There is no argument parsing for it anywhere in
  `Program.cs`. Bootstrap (`RecoveryDatabaseBootstrap.EnsureCreatedAndSeedAsync`) runs
  unconditionally at startup whenever `ASPNETCORE_ENVIRONMENT=Recovery`, *before* Kestrel starts
  listening — then `app.Run()` blocks serving HTTP indefinitely. There is no "bootstrap only and
  exit" mode. Run the built DLL directly (bypasses `launchSettings.json`, which would otherwise
  force `ASPNETCORE_ENVIRONMENT=Development` back on), poll `/readyz` to confirm bootstrap
  succeeded, then kill the process.

```powershell
docker run --rm -d --name wills-audit-pg -e POSTGRES_PASSWORD=audit -p 55555:5432 postgres:16
Start-Sleep -Seconds 4

# Fresh path: EnsureCreatedAsync + both migrations + seeds
$env:WILLAPP_DB_CONNECTION = "Host=localhost;Port=55555;Database=wills_fresh;Username=postgres;Password=audit"
$env:ASPNETCORE_ENVIRONMENT = "Recovery"
$env:WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID = "audit-admin"
$env:WILLAPP_RECOVERY_DEMO_LOOKUPS = "true"
$env:ASPNETCORE_URLS = "http://localhost:5090"
Start-Process dotnet -ArgumentList "Will-Server-master/WillApp.Server/bin/Debug/net8.0/WillApp.Server.dll" `
  -RedirectStandardOutput RECOVERY_GATE5B2AB_AUDIT/_run/bootstrap-fresh.log -RedirectStandardError RECOVERY_GATE5B2AB_AUDIT/_run/bootstrap-fresh.err.log
Start-Sleep -Seconds 8
Invoke-WebRequest http://localhost:5090/readyz -UseBasicParsing   # expect 200 — bootstrap succeeded

# Verify seeded template
psql "postgresql://postgres:audit@localhost:55555/wills_fresh" -c `
  "SELECT COUNT(*) FROM checklist_template_item; SELECT sequence_number, action_verb, title FROM checklist_template_item ORDER BY sequence_number LIMIT 5;"

# Stop the probe process (it will otherwise serve HTTP forever)
Get-NetTCPConnection -LocalPort 5090 | Select-Object -ExpandProperty OwningProcess -Unique | Stop-Process -Force
```

Expected: `/readyz` returns 200 (bootstrap didn't throw), `COUNT(*) = 28`, first five rows match
the seed. **Actually executed 2026-07-23** (via the Bash tool's POSIX equivalent, not the
PowerShell above — see Section C): confirmed 200 and `COUNT(*) = 28`.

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
$env:WILLAPP_DB_CONNECTION = "Host=localhost;Port=55555;Database=wills_upgrade;Username=postgres;Password=audit"
$env:ASPNETCORE_URLS = "http://localhost:5091"
Start-Process dotnet -ArgumentList "C:\Users\renault\Documents\AI\WILLAPP-PRECLAUDE\Will-Server-master\WillApp.Server\bin\Debug\net8.0\WillApp.Server.dll" `
  -RedirectStandardOutput RECOVERY_GATE5B2AB_AUDIT/_run/bootstrap-upgrade-preclaude.log
Start-Sleep -Seconds 8
Invoke-WebRequest http://localhost:5091/readyz -UseBasicParsing   # expect 200
Get-NetTCPConnection -LocalPort 5091 | Select-Object -ExpandProperty OwningProcess -Unique | Stop-Process -Force

# Then, from the audit branch (this working tree, unmodified), re-run bootstrap on the SAME DB
$env:ASPNETCORE_URLS = "http://localhost:5092"
Start-Process dotnet -ArgumentList "Will-Server-master/WillApp.Server/bin/Debug/net8.0/WillApp.Server.dll" `
  -RedirectStandardOutput RECOVERY_GATE5B2AB_AUDIT/_run/bootstrap-upgrade-audit.log
Start-Sleep -Seconds 8
Invoke-WebRequest http://localhost:5092/readyz -UseBasicParsing   # expect 200 — no error on existing columns/tables
Get-NetTCPConnection -LocalPort 5092 | Select-Object -ExpandProperty OwningProcess -Unique | Stop-Process -Force
```

Both runs should succeed; the second must not error on existing columns/tables, proving the
upgrade path is idempotent. **Actually executed 2026-07-23**: pre-Claude baseline bootstrapped
cleanly (21 pre-existing tables, no Gate 5B2A/5B2B tables); current audit branch then added
`checklist_template`, `checklist_template_item`, `checklist_instance`, `checklist_instance_item`,
`checklist_item_document`, `checklist_item_history`, `estate_matter`, `next_of_kin`,
`customer_wishes` and seeded exactly 28 template items with no errors. Re-ran the audit-branch
DLL a second time against the same `wills_upgrade` database: still 200, still exactly 28 items,
1 template row — confirms the migration is idempotent, not just successful once. Remove the
worktree when done:

```powershell
git worktree remove C:\Users\renault\Documents\AI\WILLAPP-PRECLAUDE
```

### B.6 — Cleanup

```powershell
docker rm -f wills-audit-pg
Remove-Item Env:WILLAPP_DB_CONNECTION
Remove-Item Env:ASPNETCORE_ENVIRONMENT
Remove-Item Env:WILLAPP_RECOVERY_DEMO_LOOKUPS
Remove-Item Env:ASPNETCORE_URLS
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

Obtain a bearer token from Keycloak (password grant against `elevate-web` in realm
`elevate-protector`; the local recovery admin user is `juan-paul`, password in
`.env.recovery.local`'s `WILLAPP_RECOVERY_ADMIN_CHANGED_PASSWORD`). Use the API's actual
published host port from `docker compose @compose ps` (Section B.7) — do not assume `8080`;
that is the container-internal port, not the host-mapped one (`.env.recovery.local` maps it to
`5081` on this host).

The endpoint paths below were **also wrong** in the prior version of this runbook (`/api/lookups
/countries`, `/api/intake/draft`, `/api/estate/create`, `/api/estate/{id}` — all 404). The real
routes come from `RouteProvider.cs` + `EndpointProvider.cs`:

| Wrong (old runbook) | Actual |
| --- | --- |
| `GET /api/lookups/countries` | `GET /api/Data/Countries` |
| `POST /api/intake/draft` | `POST /api/WillIntake/CreateDraft` |
| `POST /api/estate/create` | `POST /api/EstateMatter/Create` (body: `CustomerId`, `MatterReference`, `ConfirmDuplicate`) |
| `GET /api/estate/{id}` | `GET /api/EstateMatter/Get?estateMatterId={id}` (query param, not a route segment) |

`RECOVERY_GATE5B2B/samples/intake-min.json` referenced by the old runbook **does not exist**.
`WillIntakeCreateRequest` (`WillIntakeCreateRequest.cs`) defaults every field, and `CreateDraft`
only runs `WillIntakeValidator.ValidateDraft` (just `CountryId >= 0`) — so
`{"FirstName":"Audit","LastName":"Smoke"}` is a sufficient minimal draft body; there is no
sample file to restore.

```powershell
$apiPort = (docker compose @compose port api 8080).Split(':')[-1]   # confirm against `ps` output
$T = "<token>"

# Lookup smoke
Invoke-RestMethod -Headers @{Authorization="Bearer $T"} "http://localhost:$apiPort/api/Data/Countries"

# Will intake draft
$customerId = Invoke-RestMethod -Headers @{Authorization="Bearer $T";'Content-Type'='application/json'} `
  -Method POST "http://localhost:$apiPort/api/WillIntake/CreateDraft" -Body '{"FirstName":"Audit","LastName":"Smoke"}'

# Estate matter creation
$matterId = Invoke-RestMethod -Headers @{Authorization="Bearer $T";'Content-Type'='application/json'} `
  -Method POST "http://localhost:$apiPort/api/EstateMatter/Create" -Body (@{CustomerId=$customerId; MatterReference="AUDIT-SMOKE-001"} | ConvertTo-Json)

# Verify 28 items
$detail = Invoke-RestMethod -Headers @{Authorization="Bearer $T"} "http://localhost:$apiPort/api/EstateMatter/Get?estateMatterId=$matterId"
$detail.items.Count             # -> 28
$detail.items[0].statusText     # -> "To Do"    (fix D2 verification)
$detail.items[4].note           # sequence 5's note — see the stale-seed-data caveat below
```

**Actually executed 2026-07-23** against the running stack on port `5081`: `Countries` — n/a
(demo lookups disabled on this stack, so the list is legitimately empty, not broken); draft
created as `customerId=6`; matter created as `id=2`; `items.Count = 28`; `items[0].statusText =
"To Do"` (fix D2 confirmed live). **`items[4].note` returned `"In deceased's name"`, not `"In
the deceased's name"`** — see the stale-seed-data finding in `14_REMAINING_LIMITATIONS.md`: this
stack's `postgres-app` volume seeded its `checklist_template` row on 2026-07-22, before the D1
wording fix landed in `ExecutorChecklistTemplateV1Catalog.cs`, and `SeedChecklistTemplateV1Async`
guards on `(code, version)` so it never reseeds an existing template. The disposable fresh/upgrade
probes in B.5 (run against brand-new databases) both confirm the *current source* seeds the
correct "In the deceased's name" — this is a stale local data artifact, not a code defect.

### B.9 — Cross-user negative

Create a second, disposable Keycloak user via the *master*-realm admin API (`WILLAPP_KEYCLOAK
_ADMIN_USER`/`_PASSWORD` in `.env.recovery.local` are the `KC_BOOTSTRAP_ADMIN_*` master-realm
credentials, per `docker-compose.recovery.yml:52-53` — not an application-realm login). A newly
created user needs `firstName`/`lastName` set (Keycloak 26's declarative user profile requires
them) or password-grant login fails with `"Account is not fully set up"` even with
`requiredActions: []`. Get their token, repeat the `GET .../CreateDraft` customer's `GET
/api/WillIntake/Get?intakeId={id}` and `GET /api/EstateMatter/Get?estateMatterId={id}` calls.
Both must return HTTP 403. Delete the synthetic user afterward.

**Actually executed 2026-07-23**: created `audit-second-user`, confirmed `GET /api/WillIntake/Get
?intakeId=6` → 403 and `GET /api/EstateMatter/Get?estateMatterId=2` → 403, then deleted the user
(`DELETE .../admin/realms/elevate-protector/users/{id}` → 204).

### B.10 — External endpoint scan

The API container's base image (Debian 12 bookworm) has **no `netstat` and no `ss`** — only
`curl` and `cat`. Read the kernel's raw TCP tables instead (always available, no package
needed):

```powershell
docker compose @compose exec api sh -c "cat /proc/net/tcp; cat /proc/net/tcp6"
```

Local/remote addresses are little-endian hex (`AABBCCDD` = `DD.CC.BB.AA`), state `0A` = LISTEN,
`01` = ESTABLISHED, `06` = TIME_WAIT. Any `01` (ESTABLISHED) row whose remote address isn't
loopback (`0100007F`/`::1`) or the compose-internal `postgres-app`/`keycloak`/`mailpit`
addresses is a finding.

**Actually executed 2026-07-23**: only a `LISTEN` row on `127.0.0.11` (Docker's embedded DNS
resolver) and `TIME_WAIT` rows to `127.0.0.1:8080` (the container's own loopback health-check
traffic) were present. No `ESTABLISHED` rows at all, loopback or otherwise — no external egress.

### B.11 — Browser acceptance

Follow `RECOVERY_GATE5B2AB_AUDIT/11_BROWSER_ACCEPTANCE.md`. Screenshot the exact-28-item Estate
Matter detail, the "To Do" (with space) badge, the "In the deceased's name" note, and the
progress badge showing `Not Applicable: N` counted separately from the percent.

**Not executed 2026-07-23**: this pass verified the same facts at the API layer (B.8) instead of
through an interactive browser session — no screenshots were taken. Note the item-5 note text
caveat above applies equally to whatever the browser would show, since it's the same seeded row.

### B.12 — Record actual results

Each of the above should have its output archived under
`RECOVERY_GATE5B2AB_AUDIT/_run/` (git-ignored) and its summary line entered in
`RECOVERY_GATE5B2AB_AUDIT/10_TEST_AND_BUILD_RESULTS.md`.

## Section C — Actual results (executed 2026-07-23)

All of Section B was executed for real on this host (not just documented) on 2026-07-23, from
this working tree on `recovery/gate-5b2ab-conformance-audit`. Summary:

| Check | Result |
| --- | --- |
| `dotnet build` server (B.2) | 0 errors, 82 warnings (pre-existing nullable/unused-variable warnings, none newly introduced) |
| `dotnet build` client (B.3) | 0 errors, 114 warnings (pre-existing) |
| `dotnet test` recovery suite (B.4) | 129/129 passed, including the 3 named audit tests + 8 `ChecklistTemplateSeedNotesMatchApprovedPromptWording` InlineData cases |
| Fresh disposable-DB bootstrap (B.5) | `/readyz` 200; `checklist_template_item` count = 28 |
| Pre-Claude → audit upgrade probe (B.5) | Baseline (`8c7d214`) bootstrapped with 21 pre-existing tables; audit branch then added all Gate 5B2A/5B2B tables + seeded 28 items with no errors; re-run on the same DB was idempotent (still 28 items, 1 template row) |
| `docker compose up -d --build --force-recreate` (B.7) | All 6 services `Up (healthy)`: frontend `5080`, api `5081`, keycloak `8081` (matches `.env.recovery.local`, not the `8080` the old runbook assumed) |
| Authenticated smoke (B.8) | Draft created (`customerId=6`), matter created (`id=2`), 28 items, `statusText="To Do"` confirmed — **but item 5's seeded `note` is stale** (see finding below) |
| Cross-user negative (B.9) | Both `WillIntake/Get` and `EstateMatter/Get` returned 403 for a disposable second user |
| External endpoint scan (B.10) | No `ESTABLISHED` connections at all; only self-loopback `TIME_WAIT` and the container's own `LISTEN` |
| Browser acceptance (B.11) | Not run interactively this pass — equivalent facts confirmed via API in B.8 |

### Finding: stale checklist-template seed text in the persistent local stack

The **running** recovery stack's `postgres-app` volume (`willapp-recovery_postgres_app_data`)
seeded its `checklist_template` row on 2026-07-22 — before the D1 wording fix
("In deceased's name" → "In the deceased's name") landed in
`ExecutorChecklistTemplateV1Catalog.cs`. `RecoveryDatabaseBootstrap.SeedChecklistTemplateV1Async`
guards reseeding on `(Code, Version)` already existing, so restarting or rebuilding the
containers (even with `--force-recreate`) never re-runs the seed — only wiping the volume or
shipping a new template version would pick up the corrected text. This was confirmed as a data
artifact, not a code defect: both disposable-DB probes in this session (which start from an
empty volume) seed the correct text every time. **Not fixed in this pass** — resetting the
shared local volume was left for the operator to decide, since it would also discard whatever
other local test data (e.g. the pre-existing `smartsure.test@example.local` account) already
lives in it.
