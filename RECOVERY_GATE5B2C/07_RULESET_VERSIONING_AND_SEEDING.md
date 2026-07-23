# 07 — Ruleset Versioning and Seeding

## Model

`estate_calculator_ruleset` is a versioned header row (`code`, `version` — unique together),
immutable once seeded. Its three child tables (`estate_calculator_ruleset_tariff`,
`_plan`, `_conveyance_band`) hold every workbook constant, each tariff row annotated with a
`source_cell` string for auditability (e.g. `"Data!D54 (NOT the adjacent E54=107726)"`).

This is the "structured, normalized model" approach (as opposed to a single JSON blob), matching
the handoff bundle's recommendation and the codebase's existing convention (`ChecklistTemplate` /
`ChecklistTemplateItem` from Gate 5B2B use the same versioned-header + child-rows shape).

## Single source of truth

`EstateCalculatorRulesetV1Catalog.cs` is the only place workbook constants are hand-entered. It
is used two ways:

1. `RecoveryDatabaseBootstrap.SeedEstateCalculatorRulesetV1Async` reads it and inserts the DB rows.
2. `RecoveryGate5B2CTests` and `WillApp.Server.CalculatorParityCli` call
   `EstateCalculatorRulesetV1Catalog.ToSnapshot()` directly, so tests and the Excel-COM parity
   harness exercise the exact same numbers the seeded database would contain — without needing a
   database.

## Seeding is idempotent

`SeedEstateCalculatorRulesetV1Async` guards on `(Code, Version)` existing before inserting
anything — the same pattern as `SeedChecklistTemplateV1Async`/`V2Async`. Verified empirically: see
`18_DATABASE_MIGRATION_VERIFICATION.md` — a second bootstrap run against the same database
produced the same single ruleset row and the same 30 tariff / 8 plan / 5 conveyance-band rows.

## Immutability guard

`EstateCalculatorRulesetGuard.ThrowIfUsedAsync` mirrors `ChecklistTemplateGuard`: once any
`estate_calculation_snapshot` row references a ruleset, that ruleset is considered used and must
never be mutated in place. No code path in this gate calls it destructively (there is no "edit
ruleset" endpoint), so it is a defensive guard for future code, exactly like its Gate 5B2B
counterpart.

## Correcting a future workbook error

If management supplies a corrected workbook, the process is: extract the new constants into a
new `EstateCalculatorRulesetV2Catalog.cs`, seed it as `(ESTATE_FEE_V1, 2)` (or a new code), retire
version 1 (`retired_at` timestamp) only after version 2 exists — never edit `EstateCalculatorRulesetV1Catalog.cs`
in place. This mirrors the Gate 5B2AB.2 checklist-template-correction precedent exactly.

## Ruleset row (as seeded, verified against a real database)

| Field | Value |
| --- | --- |
| `code` | `ESTATE_FEE_V1` |
| `version` | `1` |
| `workbook_filename` | `Estate Fees Calculator - Presenting Tool.xlsx` |
| `workbook_sha256` | `daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df` |
| `trust_admin_fee_percent` | `0.8200` |
| `trust_discount_rate` | `-0.021143604168843876` |
| `approval_status` | `0` (`ManagementWorkbookParity`) |
| `effective_from` | `NULL` — management did not supply a workbook effective date; not invented |
| Tariff rows | 30 |
| Plan rows | 8 |
| Conveyance band rows | 5 |
