# 08 — Migration and Schema

## File

`Will-Server-master/WillApp.Server/DataAccess/Schema/Migration_Gate5B2C.sql` — additive only,
`CREATE TABLE IF NOT EXISTS` / `CREATE INDEX IF NOT EXISTS` throughout, no `DROP`, no destructive
statement. Follows the exact style of `Migration_Gate5B2A/5B2B/5B2AB.sql` (snake_case
tables/columns, header comment block, section comments explaining each table's role and any
immutability contract).

## New tables (5)

| Table | Purpose |
| --- | --- |
| `estate_calculator_ruleset` | Versioned header row — one per (code, version) |
| `estate_calculator_ruleset_tariff` | Flat rate/threshold constants, source-cell annotated |
| `estate_calculator_ruleset_plan` | MIB/ILB/EOP/GAP per plan |
| `estate_calculator_ruleset_conveyance_band` | The 5-row conveyancing scale |
| `estate_calculation_snapshot` | Insert-only persisted calculation, linked to Customer/EstateMatter |

## Wiring

`RecoveryDatabaseBootstrap.EnsureCreatedAndSeedAsync` gained one new line each for the migration
apply (`ApplyGate5B2CMigrationAsync`, inserted after `ApplyGate5B2ABMigrationAsync`) and the seed
call (`SeedEstateCalculatorRulesetV1Async`, inserted after the checklist template seeds) — same
try-two-paths file-location pattern (`AppContext.BaseDirectory` then `Directory.GetCurrentDirectory()`
fallback) as every prior gate's migration.

## EF model

Five new entities (`EstateCalculatorRuleset`, `EstateCalculatorRulesetTariff`,
`EstateCalculatorRulesetPlan`, `EstateCalculatorRulesetConveyanceBand`, `EstateCalculationSnapshot`)
with matching `IEntityTypeConfiguration<T>` classes in `DataAccess/Configs/`, following the
existing `NpgTable`/`NpgColumn` constant convention exactly (new nested classes added to both,
no existing constants touched). `Customer` and `EstateMatter` each gained one new
`ICollection<EstateCalculationSnapshot>` navigation property.

## Precision overrides

The app-wide `ConfigureConventions` default is `numeric(18,2)` for every `decimal` property. Two
columns explicitly override this because the workbook's own constants need more:

- `estate_calculator_ruleset_tariff.amount` → `numeric(28,8)` — several tariffs are sub-1%
  formula-literal percentages (`0.0038`, `0.0015`, `0.005`, `0.04025`) that `numeric(18,2)` would
  round to `0.00`.
- `estate_calculator_ruleset_plan.mib` → `numeric(29,2)` — the Unlimited plan's MIB is
  `9,000,000,000,000,000,000,000` (9e21, quirk Q4), which exceeds `numeric(18,2)`'s 18 total
  digits.
- `estate_calculator_ruleset.trust_discount_rate` → `numeric(19,18)` — preserves
  `-0.021143604168843876` (18 fractional digits) verbatim, per quirk Q3.

## Verification

Applied against a real, disposable Postgres 16 container (not just `EnsureCreatedAsync` on a
throwaway in-memory model) — see `18_DATABASE_MIGRATION_VERIFICATION.md` for the full transcript,
including the additive-idempotency re-run.

## EF model table-count test

`RecoveryGate3ATests.EfModelContainsCompleteRecoveryTableSet` hardcodes the full expected table
set and count. This gate's 5 new tables pushed the count from 31 to 36; the test was updated to
include them (not deleted, not weakened) — see `17_UNIT_TEST_RESULTS.md`.
