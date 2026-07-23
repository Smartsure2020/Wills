# 10 — Test and Build Results

## Honest disclosure

The audit environment (isolated Linux sandbox) has no `dotnet`, no `docker`, and no `psql`
runtime available. This file therefore records **what would run**, **what should be observed**,
and **what has been shown by static inspection alone**. Anything that requires a running .NET
runtime, a running Docker daemon, or a running PostgreSQL is deferred to Part K's runbook
(`13_COMMANDS_RUN.md`).

## Static-only conclusions from this session

- All source files reviewed compile-consistent (no missing types, no dangling references) in
  the sense that every symbol referenced by controllers, entities, and tests resolves within
  the tree. The `[Authorize]` attribute on the new controllers is picked up via ASP.NET Core's
  global usings (ImplicitUsings=enable) — this is a runtime concern only if the .csproj were
  to disable ImplicitUsings, which it does not.
- `WillApp.Server.RecoveryTests.csproj` targets net8.0 and references
  `WillApp.Server.csproj` — the audit's added tests reference symbols that exist in the
  reviewed sources.
- SQL scripts parse as PostgreSQL statements (no dialect-specific traps identified).

## What the runbook must produce

For each of the following, `13_COMMANDS_RUN.md` supplies the exact command and where to record
the output. Placeholders below stand for what the runbook will fill in.

| Check | Expected outcome | Where run |
| --- | --- | --- |
| `dotnet build Will-Server-master/WillApp.Server.sln -c Debug` | Build succeeds. Warnings unchanged from pre-audit baseline (record diff). | Host |
| `dotnet build willapp-client-master/WillApp.Client.sln -c Debug` (RECOVERY_LOCAL profile) | Build succeeds. | Host |
| `dotnet test Will-Server-master/WillApp.Server.RecoveryTests/WillApp.Server.RecoveryTests.csproj` | All existing tests pass. The 3 new audit tests pass (D1/D2/D3 assertions). | Host |
| Migration on fresh disposable database | Bootstrap completes: `ensureCreatedAsync` + `5B2A` + `5B2B` + `SeedTechnicalRows` + `SeedChecklistTemplateV1`. Row count in `checklist_template_item` = 28. | Host |
| Migration from pre-Claude schema (`8c7d214`) | Applying the two SQL migrations succeeds against a database created at `8c7d214`. | Host |
| Migration from Gate 5B2A schema (`fde7846`) | Applying only `Migration_Gate5B2B.sql` succeeds; no 5B2A table is touched. | Host |
| `docker compose -f docker-compose.recovery.yml config` | Compose renders without error. | Host |
| `docker compose -f docker-compose.recovery.yml up -d` | All six services report healthy: `db`, `keycloak`, `keycloak-db`, `api`, `client`, `nginx` (or the recovery stack's equivalent). | Host |
| Authenticated lookup smoke (`GET /lookups/countries` etc.) | 200, populated lists. | Host |
| Authenticated will-intake draft/review/submit smoke | Create → 200 with new id; Update → 200; ValidateForReview → 200 with `errors: []`; Submit → 200 stamps `SubmittedAt` and `SubmittedBy`. | Host |
| Unauthorized customer smoke | Second user cannot read the first user's intake — expected `Forbidden`. | Host |
| Estate Matter creation smoke | `POST /estate/create` returns id; `GET /estate/{id}` shows 28 items each with status `To Do`, matching template sequence. | Host |
| Exact 28-step verification | Response body contains `Items[]` of length 28 with sequences 1..28 in order. | Host |
| Checklist transition smoke | Mark item 5 Done → 200. History for item 5 shows `previous_status = 0`, `new_status = 1`, `actor_account_id = <authenticated user>`, `occurred_at ≈ now`. Mark item 16 Not Applicable without reason → 400 with the reason message. Mark item 16 Not Applicable with reason → 200; `NotApplicableReason` persisted. | Host |
| Database history verification | `SELECT COUNT(*) FROM checklist_item_history WHERE checklist_instance_item_id = <id>` matches the number of transitions applied. | Host |
| External-endpoint scan | The API container should not reach any host outside the compose network in normal operation. Existing egress issue is documented in `RECOVERY_GATE5B2B/12_REMAINING_LIMITATIONS.md`. | Host |
| Visible browser run | Nav → "Will Intake" and "Estate Matters" load; new intake and matter creation succeed end-to-end. | Host |

## Warnings the runbook must categorize

Warnings should be recorded in two buckets in the runbook's output:

- **Pre-existing** (present at commit `8c7d214`)
- **Introduced by this audit** (only if newly appearing after the audit commit)

If any warning falls into the second bucket, the audit branch must not be merged without
addressing it.
