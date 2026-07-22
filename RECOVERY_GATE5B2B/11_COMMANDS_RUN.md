# Gate 5B2B -- Commands Run

All commands below were executed directly in this environment (Windows, Docker Desktop present,
.NET SDK 8.0.422) against the branch `recovery/gate-5b2b-estate-executor-workflow`.

## Branch setup

```
git checkout -b recovery/gate-5b2b-estate-executor-workflow   # from recovery/gate-5b2a-will-intake @ fde7846
```

## Server build

```
cd Will-Server-master/WillApp.Server
dotnet build --nologo -v quiet --no-incremental
```
Result: `Build succeeded. 0 Error(s). 82 Warning(s)` (see `08_TEST_RESULTS.md` for the
pre-existing/new split).

## Test run

```
cd Will-Server-master/WillApp.Server.RecoveryTests
dotnet test --nologo -v quiet
```
Result: `Passed! - Failed: 0, Passed: 114, Skipped: 0, Total: 114`

## Client build (RECOVERY_LOCAL)

```
cd willapp-client-master/WillApp.Client
dotnet build --nologo -v quiet --no-incremental
```
Result: `Build succeeded. 0 Error(s). 114 Warning(s)` (0 from the new Estate Matter files).

## Docker recovery stack

```
docker compose -f docker-compose.recovery.yml config      # validated the compose file parses
docker compose -f docker-compose.recovery.yml up --build -d
docker compose -f docker-compose.recovery.yml ps -a
docker exec willapp-recovery-postgres-app-1 psql -U willapp_recovery -d willapp_recovery -c "\dt"
docker exec willapp-recovery-postgres-app-1 psql -U willapp_recovery -d willapp_recovery \
  -c "SELECT code, version, title FROM checklist_template;" \
  -c "SELECT count(*) FROM checklist_template_item;" \
  -c "SELECT sequence_number, action_verb, title FROM checklist_template_item ORDER BY sequence_number LIMIT 3;" \
  -c "SELECT sequence_number, action_verb, title FROM checklist_template_item ORDER BY sequence_number DESC LIMIT 3;"
docker compose -f docker-compose.recovery.yml restart api   # re-check seed idempotency
docker exec willapp-recovery-postgres-app-1 psql -U willapp_recovery -d willapp_recovery \
  -c "SELECT count(*) FROM checklist_template;" -c "SELECT count(*) FROM checklist_template_item;"
curl -s -o /dev/null -w "%{http_code}" http://localhost:5081/readyz
curl -s -o /dev/null -w "%{http_code}" http://localhost:5081/api/EstateMatter/List
```

Results: all 6 containers reported healthy; `\dt` listed all 30 expected tables (see
`09_BROWSER_ACCEPTANCE.md`); `checklist_template` had exactly 1 row (`EXECUTOR_28`, v1) and
`checklist_template_item` had exactly 28 rows in the correct order both before and after
restarting the `api` container (idempotent seed, confirmed against a live database); `/readyz`
returned `200`; the unauthenticated `EstateMatter/List` call returned `401`. See
`09_BROWSER_ACCEPTANCE.md` for the full results and what could not be completed (authenticated
smoke test / interactive browser walkthrough) due to the application-realm test credential not
being available in this session.

## External-endpoint scan

```
grep -rniE "https?://" Will-Server-master/WillApp.Server/Controllers/EstateMatters \
  willapp-client-master/WillApp.Client/Pages/EstateMatter*.razor* \
  willapp-client-master/WillApp.Client/Core/Http/IEstateMatterRestService.cs \
  willapp-client-master/WillApp.Client/Core/Models/EstateMatterModels.cs
```
Result: no matches -- the new Estate Matter code contains no hard-coded external URLs; the client
only talks to the existing local API base address (`StringProvider.ApiAddress`) via the same
Refit registration pattern as every other REST service.
