# 06 — Schema and Migration Audit

## Migration inventory

| Path | Introduced by | Kind |
| --- | --- | --- |
| `Will-Server-master/WillApp.Server/DataAccess/Schema/Tables.sql` | Inherited | Baseline DDL |
| `Will-Server-master/WillApp.Server/DataAccess/Schema/Migration_Gate5B2A.sql` | `fde7846` | Additive migration |
| `Will-Server-master/WillApp.Server/DataAccess/Schema/Migration_Gate5B2B.sql` | `fee573e` | Additive migration |

No EF `Migrations/` folder is used — this project ships raw SQL scripts and calls them from
`RecoveryDatabaseBootstrap.ApplyGate5B2*MigrationAsync` after
`context.Database.EnsureCreatedAsync()`. The scripts must therefore be safe against both a
freshly-created database (idempotent) and a schema that already has the target shape.

## Ordering and determinism

The bootstrap applies migrations in a fixed order and always after `EnsureCreatedAsync`:

```
EnsureCreatedAsync()
 → ApplyGate5B2AMigrationAsync()
 → ApplyGate5B2BMigrationAsync()
 → SeedTechnicalRowsAsync()
 → SeedChecklistTemplateV1Async()
 → (Recovery+enabled)  SeedDemoLookupRowsAsync()
```

`RecoveryBootstrapAppliesMigrationBeforeSeeding` and
`BootstrapSeedsTemplateGuardedOnCodeAndVersionSoRestartsNeverDuplicate` lock this ordering in.

## Migration_Gate5B2A.sql

Statements:

- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS initial text NOT NULL DEFAULT ''`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS maiden_name text NOT NULL DEFAULT ''`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS language text NOT NULL DEFAULT ''`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS intake_status integer NOT NULL DEFAULT 0`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS submitted_at timestamp without time zone NULL`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS submitted_by text NULL`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS updated_at timestamp without time zone NULL`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS row_version integer NOT NULL DEFAULT 1`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS elevate_executor_nominated boolean NULL`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS other_executor_nominated boolean NULL`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS other_executor_name text NULL`
- `ALTER TABLE customer ADD COLUMN IF NOT EXISTS other_executor_relationship text NULL`
- `ALTER TABLE customer ALTER COLUMN wishes_id DROP NOT NULL`
- `ALTER TABLE customer ALTER COLUMN marital_status_id DROP NOT NULL`
- `ALTER TABLE customer ALTER COLUMN country_id DROP NOT NULL`
- `ALTER TABLE relation ADD COLUMN IF NOT EXISTS initial text NOT NULL DEFAULT ''`
- `ALTER TABLE relation ADD COLUMN IF NOT EXISTS maiden_name text NOT NULL DEFAULT ''`
- `ALTER TABLE relation ADD COLUMN IF NOT EXISTS date_of_birth timestamp without time zone NULL`
- `ALTER TABLE relation ADD COLUMN IF NOT EXISTS id_number text NOT NULL DEFAULT ''`
- `CREATE TABLE IF NOT EXISTS next_of_kin (...)` with `CREATE UNIQUE INDEX IF NOT EXISTS ix_next_of_kin_customer_id ON next_of_kin (customer_id)`
- `CREATE TABLE IF NOT EXISTS customer_wishes (...)` with matching unique index

All statements are `IF NOT EXISTS` or `DROP NOT NULL` (only ever loosens constraints — never
tightens or drops columns/tables). Safe to re-run.

## Migration_Gate5B2B.sql

Only new-table statements. No changes to Gate 5B2A tables. Includes:

- `estate_matter` (PK `id serial`; FK to `customer`; FK to `account` on `assigned_owner` and
  `created_by`; nullable `closed_date`; `row_version` for concurrency).
- `checklist_template` + unique index on `(code, version)`.
- `checklist_template_item` + unique index on `(template_id, sequence_number)`.
- `checklist_instance` (FK to matter + template).
- `checklist_instance_item` + unique index on `(checklist_instance_id, template_item_id)`;
  `row_version` concurrency token; FK to `account` on `assigned_to` and `actor_account_id`.
- `checklist_item_history` — `bigserial` PK so history can grow without wrapping;
  `actor_account_id NOT NULL` (audit rows always carry an actor); `.notes` + `.correlation_id`
  for traceability.
- `checklist_item_document` join table with composite PK — links to existing `document.id` (a
  bigint per the reference), does not store file paths.

All statements are `CREATE TABLE IF NOT EXISTS` / `CREATE INDEX IF NOT EXISTS`.

## Foreign keys and constraints

| Table | FK | On delete |
| --- | --- | --- |
| `next_of_kin.customer_id` | → `customer(id)` | Default (RESTRICT) |
| `customer_wishes.customer_id` | → `customer(id)` | Default |
| `estate_matter.customer_id` | → `customer(id)` | Default |
| `estate_matter.assigned_owner` | → `account(id)` | Default |
| `estate_matter.created_by` | → `account(id)` | Default |
| `checklist_template.created_by` | → `account(id)` | Default |
| `checklist_template_item.template_id` | → `checklist_template(id)` | Default |
| `checklist_instance.estate_matter_id` | → `estate_matter(id)` | Default |
| `checklist_instance.template_id` | → `checklist_template(id)` | Default |
| `checklist_instance.created_by` | → `account(id)` | Default |
| `checklist_instance_item.checklist_instance_id` | → `checklist_instance(id)` | Default |
| `checklist_instance_item.template_item_id` | → `checklist_template_item(id)` | Default |
| `checklist_instance_item.assigned_to` | → `account(id)` | Default |
| `checklist_instance_item.actor_account_id` | → `account(id)` | Default |
| `checklist_item_history.checklist_instance_item_id` | → `checklist_instance_item(id)` | Default |
| `checklist_item_history.actor_account_id` | → `account(id)` | Default |
| `checklist_item_document.checklist_instance_item_id` | → `checklist_instance_item(id)` | (composite PK) |
| `checklist_item_document.document_id` | → `document(id)` | (composite PK) |

**Unsafe deletion cascades**: none introduced. All FKs use the default (RESTRICT) behaviour, so
deleting a `customer` will fail if any dependent row exists — the correct posture for a legal
records system. No `ON DELETE CASCADE` was added.

## Decimal precision

`Customer.MonthlyIncome` is declared `decimal` in C# and stored via the inherited numeric
column. No new decimal columns were added in 5B2A/5B2B (fees are not implemented in this gate).

## Date/time semantics

All new timestamp columns use `timestamp without time zone`. The code that writes them:

- `EstateMatter.OpenedDate` = `DateTime.UtcNow`
- `EstateMatter.DateCreated` = `DateTime.UtcNow`
- `EstateMatter.UpdatedAt` = `DateTime.UtcNow`
- `ChecklistInstance.DateCreated` = `DateTime.UtcNow`
- `ChecklistItemHistory.OccurredAt` = `DateTime.UtcNow`

Inherited code in `WillIntakeController` uses `DateTime.Now` (local time) for
`Customer.DateCreated`/`.SubmittedAt`/`.UpdatedAt` — that's an inherited style mismatch, not
something 5B2B introduced. Not remediated in this gate. Recorded in `14_REMAINING_LIMITATIONS.md`.

## Concurrency tokens

- `customer.row_version` (5B2A): incremented in `WillIntakeController.UpdateDraft`, compared
  against `request.RowVersion` when supplied.
- `estate_matter.row_version` (5B2B): compared in `AssignOwner`, `SetMatterStatusAsync` (which
  handles `Close`/`Reopen`).
- `checklist_instance_item.row_version` (5B2B): compared in `TransitionItem`.

None of these use EF's `IsConcurrencyToken()` mapping — they are checked explicitly in code.
That is intentional because the update paths already read the row for authorization, so a
manual check adds no round trip.

## Delete behaviour

No delete endpoints are exposed for any Gate 5B2A or Gate 5B2B entity. Soft-delete is not
introduced. The inherited `Customer.Active` flag remains and the new list endpoint filters on
it.

## No destructive table rebuild

Verified by `MigrationScriptIsAdditiveAndIdempotent` in both `RecoveryGate5B2ATests` and
`RecoveryGate5B2BTests`: `DROP TABLE` and `DROP COLUMN` are asserted absent.

## Silent data conversion — checked

- The migration does **not** rewrite existing `wishes_id` values into `customer_wishes` rows.
  The rule ("Do not silently convert an old WishesId into the new structured wishes model") is
  observed.
- The migration does **not** re-label existing `Relation` rows as `Spouse`/`Child`/`NextOfKin`.
  `next_of_kin` is a separate table populated only via new intake code; child/spouse continue
  to be Relations with the correct `RelationTypeId`.

## Migration and bootstrap seed interaction

`SeedTechnicalRowsAsync` and `SeedChecklistTemplateV1Async` run after all migrations, so they
always see the target schema. `SeedTechnicalRowsAsync` inserts FlowType 1 and AccountType 2 as
prerequisites for downstream FKs. `SeedChecklistTemplateV1Async` inserts the template and its
28 items in a single `SaveChangesAsync` boundary per phase (template first to get its `Id`,
then items).

## Rollback strategy

**Recovery-only local environments**: rollback is destructive — drop the database and recreate.
The recovery bootstrap will rebuild the schema and re-seed on next startup.

**Anything else**: there is no safe "down" migration path for the columns and tables Claude
added, and this audit does not claim otherwise. If a rollback becomes necessary for a
non-recovery environment, the plan should be:

1. Take a full backup of the affected database (`pg_dump`).
2. Manually drop the new tables (`checklist_item_document`, `checklist_item_history`,
   `checklist_instance_item`, `checklist_instance`, `checklist_template_item`,
   `checklist_template`, `estate_matter`, `customer_wishes`, `next_of_kin`) in that order.
3. Drop the added `customer.*` and `relation.*` columns manually.
4. Re-tighten the `wishes_id`/`marital_status_id`/`country_id` NOT NULL constraints if the
   pre-existing data supports it — this may fail if any row now has NULL there.

Because step 4 is data-dependent, EF "down migrations" alone would not be a safe production
rollback. This document is deliberately explicit about that.
