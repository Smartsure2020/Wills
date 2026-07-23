# 10 — Test and Build Results

## Update 2026-07-23 (later) — Six remediation fixes: built, tested, live-verified

See `09_DEVIATIONS_FOUND_AND_FIXED.md` ("Remediated 2026-07-23") for what each fix does. Summary
of the verification for this pass:

- **Builds**: server 0 errors / 84 warnings (+2 over the prior 82, both the standard EF
  nullable-navigation `CS8618` pattern on the two new `CustomerIntakeHistory` navigation
  properties — matches every other history/join entity in this codebase, not a new class of
  warning). Client 0 errors / 114 warnings (unchanged).
- **Unit tests**: 139/139 passed (was 129) — 1 existing test updated for the new 31st EF table
  (`customer_intake_history`), 4 existing tests that asserted internals of the now-retired
  `CustomerAddPage` replaced with tests asserting the retirement instead, 9 new tests added in
  `RecoveryGate5B2ABTests.cs` covering all six items.
- **Migration**: new `Migration_Gate5B2AB.sql` (nullable `is_smoker`/`effective_from`, new
  `customer_intake_history` table) applied cleanly to the *existing* persistent
  `willapp-recovery_postgres_app_data` volume with no errors — confirmed via `psql`
  (`is_nullable = YES` on both columns; new table present with its FK/index).
- **Live verification against the running stack** (not just source-level tests):
  1. `GET /api/Customer/AdvancedSearch` → confirmed exactly the 7 approved fields, no PII.
  2. Other-executor toggle sequence, including a **deliberately adversarial** second request
     that kept stale name/relationship in the body alongside `OtherExecutorNominated: false` —
     server nulled both fields anyway.
  3. `ValidateForReview` on a fully valid draft → `{isValid: true}`, then `Get` showed
     `intakeStatus: 1` (ReadyForReview) actually persisted.
  4. Submit → Reopen → post-reopen edit → `GET /api/WillIntake/History` → all three entries
     present with actor account id, display name, and timestamp.
  5. `IsSmoker` stayed `null` through create/update/validate-for-review without being coerced.
- **A bug live verification caught that the unit tests missed**: the first cut of the
  post-submission-edit history logic checked `customer.SubmittedAt.HasValue`, which
  `Reopen()` already clears to `null` — so an edit made after reopening silently wrote no
  history row, even though all 9 new unit tests passed (they only checked the right symbols
  appeared in the source, not that the runtime path was reachable). Running the actual
  Submit → Reopen → Edit → History sequence against the live API caught it immediately
  (2 entries instead of 3). Fixed by keying off history-row existence instead of
  `SubmittedAt`, rebuilt, retested (139/139 still green), and re-verified live — this is the
  concrete example of why this pass insisted on live verification over trusting static/unit
  test coverage alone.

## Update 2026-07-23 — Part K runbook actually executed

The original audit sandbox had no `dotnet`, `docker`, or `psql`. That gap has since been closed:
on 2026-07-23, the full Part K runbook (`13_COMMANDS_RUN.md` Section B) was executed for real on
the Windows/.NET/Docker host, on this branch. Full detail and exact commands are in
`13_COMMANDS_RUN.md` Section C; the summary:

- Server + client builds: 0 errors (82 and 114 pre-existing warnings respectively, no new ones).
- Recovery test suite: **129/129 passed**, including the 3 audit tests named below plus the 8
  `ChecklistTemplateSeedNotesMatchApprovedPromptWording` InlineData cases.
- Disposable-DB fresh bootstrap: `checklist_template_item` count = 28, confirmed via `psql`.
- Disposable-DB upgrade probe (pre-Claude `8c7d214` → this audit branch, via a separate git
  worktree, not a mixed-tree checkout): baseline bootstrapped cleanly, audit branch then applied
  both migrations and seeded 28 items with zero errors, and a second re-run against the same
  database was idempotent.
- `docker compose up -d --build --force-recreate`: all 6 services `Up (healthy)` on
  frontend `5080` / api `5081` / keycloak `8081`.
- Authenticated smoke test against the live stack: draft + estate matter created via the real
  API routes, exactly 28 checklist items returned, `statusText` shows `"To Do"` (fix D2 confirmed
  live).
- Cross-user negative: a disposable second Keycloak user got `403` on both the intake and estate
  matter records, then was deleted.
- External endpoint scan: no `ESTABLISHED` connections at all inside the API container besides
  its own loopback.

**One finding did not pass clean**: the *live* stack's checklist item 5 note reads `"In
deceased's name"` (missing "the"), not the corrected `"In the deceased's name"` that
`ExecutorChecklistTemplateV1Catalog.cs` and the passing unit test both assert. This is because
the running stack's Postgres volume seeded that row on 2026-07-22, before the wording fix landed,
and the bootstrap's `(Code, Version)` reseed guard means it's never revisited. Both disposable-DB
probes in this session (starting from empty volumes) confirm the *current source* seeds the
correct text — so this is a stale local data artifact in one persistent volume, not a code
regression. See `14_REMAINING_LIMITATIONS.md` for the resolution options.

Browser acceptance (`11_BROWSER_ACCEPTANCE.md`) was **not** re-run interactively this pass — the
same facts were confirmed via direct API calls instead of clicking through the UI.

## Honest disclosure (original, 2026-07-2x — superseded above for anything now executed)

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
