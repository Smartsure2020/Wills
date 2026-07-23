# Commands Run

Condensed log of the substantive commands executed during this gate (Bash tool, POSIX/Git Bash on
Windows). Ports and credentials below are the local recovery-only synthetic values from
`.env.recovery.local`.

## Baseline / worktree

```bash
git status --short; git log --oneline -5
git reset --hard recovery/gate-5b2ab-conformance-audit   # inside a fresh worktree branched from origin/main by mistake
git branch -m worktree-gate-5b2ab2-final-closure recovery/gate-5b2ab2-final-closure
```

## Build and test

```bash
dotnet build Will-Server-master/WillApp.Server.sln
dotnet test Will-Server-master/WillApp.Server.RecoveryTests
dotnet build willapp-client-master/WillApp.Client.sln
```

## Fresh disposable-database probe

```bash
docker run --rm -d --name wills-gate5b2ab2-pg -e POSTGRES_PASSWORD=audit -p 55556:5432 postgres:16
WILLAPP_DB_CONNECTION="Host=localhost;Port=55556;Database=wills_fresh;Username=postgres;Password=audit" \
ASPNETCORE_ENVIRONMENT=Recovery WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID=gate5b2ab2-admin \
WILLAPP_RECOVERY_DEMO_LOOKUPS=true ASPNETCORE_URLS=http://localhost:5093 \
  dotnet Will-Server-master/WillApp.Server/bin/Debug/net8.0/WillApp.Server.dll &
curl http://localhost:5093/readyz
docker exec wills-gate5b2ab2-pg psql -U postgres -d wills_fresh -c "SELECT ... FROM checklist_template ..."
kill <pid>   # then rerun on the same DB (port 5094) to confirm idempotence
docker rm -f wills-gate5b2ab2-pg
```

## Live shared-stack rebuild and verification

```bash
docker compose -f docker-compose.recovery.yml --env-file .env.recovery.local config --quiet
docker compose -f docker-compose.recovery.yml --env-file .env.recovery.local up -d --build --force-recreate api frontend
docker compose -f docker-compose.recovery.yml --env-file .env.recovery.local ps
docker exec willapp-recovery-postgres-app-1 psql -U willapp_recovery -d willapp_recovery -c "SELECT ... FROM checklist_template ..."
docker compose -f docker-compose.recovery.yml --env-file .env.recovery.local restart api   # idempotence rerun, live DB
```

(Rebuilt `api` a second time after the `UpdateDraft` regression fix was made, same command scoped
to `api` only.)

## Authenticated API smoke (Will Intake + Estate Matter lifecycle)

```bash
TOKEN=$(curl -X POST http://localhost:8081/realms/elevate-protector/protocol/openid-connect/token \
  -d grant_type=password -d client_id=elevate-web -d username=juan-paul -d password=<from .env.recovery.local> \
  | python -c "import sys,json;print(json.load(sys.stdin)['access_token'])")

curl -H "Authorization: Bearer $TOKEN" -X POST http://localhost:5081/api/WillIntake/CreateDraft -d '{...}'
curl -H "Authorization: Bearer $TOKEN" -X PUT  http://localhost:5081/api/WillIntake/UpdateDraft?intakeId=9 -d '{...}'
curl -H "Authorization: Bearer $TOKEN" -X POST http://localhost:5081/api/WillIntake/ValidateForReview?intakeId=9
curl -H "Authorization: Bearer $TOKEN" -X POST http://localhost:5081/api/WillIntake/Submit?intakeId=9
curl -H "Authorization: Bearer $TOKEN" -X POST http://localhost:5081/api/WillIntake/Reopen?intakeId=9
curl -H "Authorization: Bearer $TOKEN" -X POST http://localhost:5081/api/WillIntake/Submit?intakeId=9   # resubmit
curl -H "Authorization: Bearer $TOKEN" http://localhost:5081/api/WillIntake/History?intakeId=9

curl -H "Authorization: Bearer $TOKEN" -X POST http://localhost:5081/api/EstateMatter/Create -d '{"CustomerId":9,"MatterReference":"GATE5B2AB2-SMOKE-001"}'
curl -H "Authorization: Bearer $TOKEN" http://localhost:5081/api/EstateMatter/Get?estateMatterId=3
curl -H "Authorization: Bearer $TOKEN" -X POST http://localhost:5081/api/EstateMatter/TransitionItem -d '{"ChecklistInstanceItemId":57,"Status":1,...}'
curl -H "Authorization: Bearer $TOKEN" -X POST http://localhost:5081/api/EstateMatter/TransitionItem -d '{"ChecklistInstanceItemId":58,"Status":2,...}'   # N/A, reason required
curl -H "Authorization: Bearer $TOKEN" http://localhost:5081/api/EstateMatter/ItemHistory?checklistInstanceItemId=57
curl -H "Authorization: Bearer $TOKEN" http://localhost:5081/api/EstateMatter/Get?estateMatterId=1   # pre-existing v1 matter, unchanged
```

## Cross-user negative

```bash
MASTER_TOKEN=$(curl -X POST http://localhost:8081/realms/master/protocol/openid-connect/token \
  -d grant_type=password -d client_id=admin-cli -d username=recovery-admin -d password=<from .env.recovery.local> | ...)
curl -H "Authorization: Bearer $MASTER_TOKEN" -X POST http://localhost:8081/admin/realms/elevate-protector/users -d '{"username":"gate5b2ab2-second-user", ...}'
# (updated with an email — Keycloak 26 rejected password grant without one)
SECOND_TOKEN=$(curl -X POST http://localhost:8081/realms/elevate-protector/protocol/openid-connect/token -d ... | ...)
curl -H "Authorization: Bearer $SECOND_TOKEN" http://localhost:5081/api/WillIntake/Get?intakeId=9        # 403
curl -H "Authorization: Bearer $SECOND_TOKEN" http://localhost:5081/api/WillIntake/History?intakeId=9    # 403
curl -H "Authorization: Bearer $SECOND_TOKEN" http://localhost:5081/api/EstateMatter/Get?estateMatterId=3 # 403
curl -H "Authorization: Bearer $SECOND_TOKEN" -X POST http://localhost:5081/api/EstateMatter/TransitionItem -d '{...}' # 403
curl -H "Authorization: Bearer $SECOND_TOKEN" http://localhost:5081/api/EstateMatter/ItemHistory?checklistInstanceItemId=57 # 403
curl -H "Authorization: Bearer $MASTER_TOKEN" -X DELETE http://localhost:8081/admin/realms/elevate-protector/users/<id>
```

## External connection scan

```bash
docker compose -f docker-compose.recovery.yml --env-file .env.recovery.local exec api sh -c \
  "cat /proc/net/tcp; cat /proc/net/tcp6"
```

## Browser-automation attempt (unsuccessful — see 06_BROWSER_ACCEPTANCE.md)

```bash
bash ~/.claude/skills/gstack/setup
bash ~/.claude/skills/gstack/browse/scripts/build-node-server.sh   # failed: bun build multi-output-file error
```
