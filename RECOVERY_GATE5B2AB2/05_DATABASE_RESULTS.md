# Database Results

## A. Fresh disposable PostgreSQL database

A scratch `postgres:16` container was used so nothing shared was touched
(`docker run --rm -d --name wills-gate5b2ab2-pg -e POSTGRES_PASSWORD=audit -p 55556:5432 postgres:16`).
The built server DLL was run directly against it (`WILLAPP_DB_CONNECTION` pointed at
`localhost:55556`, `ASPNETCORE_ENVIRONMENT=Recovery`), following the same probe pattern used in
the Gate 5B2AB audit.

```
GET /readyz -> 200
```

```sql
SELECT id, code, version, title, retired_at IS NOT NULL AS retired FROM checklist_template ORDER BY version;
```
```
 id |    code     | version |                 title                  | retired
----+-------------+---------+----------------------------------------+---------
  1 | EXECUTOR_28 |       1 | Executor Administration Checklist (v1) | t
  2 | EXECUTOR_28 |       2 | Executor Administration Checklist (v2) | f
```

```
 template_id | count
-------------+-------
           1 |    28
           2 |    28
```

Item 5's note is `"In the deceased's name"` for **both** versions on a fresh install (there is no
stale data to preserve on a brand-new database — both versions are seeded from the current,
correct source in the same bootstrap run).

## B. Seed idempotence rerun (same disposable database)

The process was stopped and restarted against the same `wills_fresh` database.

```
GET /readyz -> 200
```

Re-queried: still exactly 2 template rows (versions 1 and 2), still 28 items each. No duplication.

Disposable container removed afterward (`docker rm -f wills-gate5b2ab2-pg`).

## C. Migration/seed against the current (live, shared) recovery database

This is the meaningful real-world case: the live `willapp-recovery-postgres-app-1` volume already
had version 1 seeded on 2026-07-22 with the genuinely stale item-5 wording, and 2 pre-existing
Estate Matters referencing it.

**Before rebuild:**
```
 id |    code     | version |                 title                  | retired
----+-------------+---------+----------------------------------------+---------
  1 | EXECUTOR_28 |       1 | Executor Administration Checklist (v1) | f
```
item 5 note: `"In deceased's name"` (stale). 2 `checklist_instance` rows reference `template_id=1`.

**Rebuild:** `docker compose -f docker-compose.recovery.yml --env-file .env.recovery.local up -d
--build --force-recreate api frontend`, run from this worktree (build context resolves to this
worktree's `Will-Server-master`/`willapp-client-master`, but the compose project name `willapp-
recovery` and its named volumes are shared and untouched — no volume was recreated or wiped).

**After rebuild:**
```
 id |    code     | version |                 title                  | retired
----+-------------+---------+----------------------------------------+---------
  1 | EXECUTOR_28 |       1 | Executor Administration Checklist (v1) | t
  2 | EXECUTOR_28 |       2 | Executor Administration Checklist (v2) | f
```
```
 version |          note
---------+------------------------
       1 | In deceased's name        <- preserved exactly as it was
       2 | In the deceased's name    <- corrected, new version
```
```
 template_id | count
-------------+-------
           1 |    28
           2 |    28
```
```
 ci.template_id | count
-----------------+-------
               1 |     2   <- both pre-existing Estate Matters unaffected
```

This is the exact scenario Task 4 targets: the fix lands without disturbing existing data.

## D. Seed idempotence rerun (live shared database)

`docker compose ... restart api` against the same database.

Re-queried: still exactly 2 template rows, still 28 items each per version, `retired_at`
unchanged. No duplication against real, populated data either.

## E. Docker six-service health after rebuild

```
willapp-recovery-api-1                 Up (healthy)
willapp-recovery-frontend-1            Up (healthy)
willapp-recovery-keycloak-1            Up (healthy)
willapp-recovery-mailpit-1             Up (healthy)
willapp-recovery-postgres-app-1        Up (healthy)
willapp-recovery-postgres-keycloak-1   Up (healthy)
```

Actual published host ports confirmed via `docker compose ps`: frontend `5080`, API `5081`,
Keycloak `8081` — matching the brief's assumption, no override was in effect on this host.
