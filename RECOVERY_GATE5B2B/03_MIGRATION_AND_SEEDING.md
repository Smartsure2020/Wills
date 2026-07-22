# Gate 5B2B -- Migration and Seeding

## Migration mechanism

This codebase does not use `dotnet ef migrations`. `RecoveryDatabaseBootstrap.EnsureCreatedAndSeedAsync`
calls `Database.EnsureCreatedAsync()` (a fresh database gets the current EF model directly), then
applies additive, idempotent hand-written SQL scripts for databases that predate a given gate, then
seeds. Gate 5B2B follows Gate 5B2A's exact pattern:

```
EnsureCreatedAsync()
  -> ApplyGate5B2AMigrationAsync(context)   // unchanged
  -> ApplyGate5B2BMigrationAsync(context)   // new
  -> SeedTechnicalRowsAsync(...)            // unchanged
  -> SeedChecklistTemplateV1Async(context)  // new
```

`ApplyGate5B2BMigrationAsync` executes
`Will-Server-master/WillApp.Server/DataAccess/Schema/Migration_Gate5B2B.sql` via
`ExecuteSqlRawAsync`. Every statement uses `CREATE TABLE IF NOT EXISTS` / `CREATE INDEX IF NOT
EXISTS` / `CREATE UNIQUE INDEX IF NOT EXISTS` -- there is no `DROP`, no `ALTER ... DROP`, and no
statement that could destroy existing data. On a database freshly created by `EnsureCreatedAsync`
(which already matches the current EF model, tables included), the script's `IF NOT EXISTS`
guards make it a full no-op; on a database that only has Gate 5B2A's shape, the script adds
exactly the 7 new tables and their indexes.

## New tables

`estate_matter`, `checklist_template`, `checklist_template_item`, `checklist_instance`,
`checklist_instance_item`, `checklist_item_history`, `checklist_item_document` -- see
`01_ESTATE_MATTER_MODEL.md` for the shape and `Migration_Gate5B2B.sql` for the exact DDL.

## Uniqueness / integrity guarantees

- `ix_checklist_template_code_version` -- unique `(code, version)`: no duplicate template
  versions.
- `ix_checklist_template_item_template_sequence` -- unique `(template_id, sequence_number)`: no
  duplicate steps within a template version, and restarting the app never duplicates the seeded
  28 rows because `SeedChecklistTemplateV1Async` first checks whether `(EXECUTOR_28, 1)` already
  exists and returns immediately if so.
- `ix_checklist_instance_item_instance_template_item` -- unique `(checklist_instance_id,
  template_item_id)`: an instance can never get two rows for the same template step.
- `estate_matter` has **no** uniqueness constraint on `customer_id` -- multiple Estate Matters per
  customer are schema-legal, per the gate's architecture decision; accidental duplicates are
  prevented in the application layer only (`EstateMatterController.Create`'s "existing open
  matter" conflict check, see `03_MIGRATION_AND_SEEDING.md` -> Task 4 workflow in
  `01_ESTATE_MATTER_MODEL.md`/controller).

## No historical data migration

No existing Customer, Flow, or FlowControl rows are backfilled into Estate Matter / Checklist
records. Estate Matters are only ever created going forward, explicitly, through
`EstateMatterController.Create`, for a specific Customer.

## Rollback instructions

Because the migration is purely additive (new tables only, no altered/dropped columns on
existing tables), rollback is: stop the API, then drop the 7 new tables (in FK-safe order) if a
full revert of this gate's schema is required:

```sql
DROP TABLE IF EXISTS checklist_item_document;
DROP TABLE IF EXISTS checklist_item_history;
DROP TABLE IF EXISTS checklist_instance_item;
DROP TABLE IF EXISTS checklist_instance;
DROP TABLE IF EXISTS checklist_template_item;
DROP TABLE IF EXISTS checklist_template;
DROP TABLE IF EXISTS estate_matter;
```

No existing table (`customer`, `flow`, `flow_control`, `document`, etc.) is altered by this gate,
so no rollback is needed for them. This script is documentation only -- it is intentionally not
wired into the application (this gate has no automatic downgrade path, matching Gate 5B2A's
precedent of forward-only migrations).
