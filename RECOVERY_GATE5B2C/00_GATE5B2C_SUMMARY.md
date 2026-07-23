# Gate 5B2C — Estate Fees Calculator Exact Workbook Parity — Summary

## What this gate delivers

A server-side authoritative estate-fee calculator that reproduces
`Estate Fees Calculator - Presenting Tool.xlsx` exactly, wired into the existing WillApp stack
(.NET 8 Blazor WASM + ASP.NET Core Web API + EF Core + PostgreSQL + Keycloak). The Blazor client
is presentation only — every fee calculation is computed server-side and returned to the client,
never computed in the browser.

## Workbook fingerprint

| Field | Value |
| --- | --- |
| File | `Estate Fees Calculator - Presenting Tool.xlsx` |
| SHA-256 | `daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df` |
| Recomputed against authoritative external copy | **Match** — see `01_WORKBOOK_FINGERPRINT_RECONCILIATION.md` |
| Total formulas | 134 (56 visible outputs, 9 hidden deps of visible, 62 hidden alternatives, 4 helper/test/orphan, 3 helper-error/test) |

## What was built

- `WillApp.Server/Calculator/` — pure, stateless calculation engine (`EstateCalculatorEngine.Calculate`), Excel-compat helpers (`ExcelPv.cs` — the one `double` boundary; `ExcelMath.cs`), input/output DTOs, ruleset snapshot value objects.
- `WillApp.Server/DataAccess/Entities/EstateCalculatorRuleset*.cs`, `EstateCalculationSnapshot.cs` — versioned ruleset + insert-only snapshot persistence.
- `WillApp.Server/DataAccess/Schema/Migration_Gate5B2C.sql` — 5 new additive tables.
- `WillApp.Server/DataAccess/Recovery/EstateCalculatorRulesetV1Catalog.cs` — the single source of truth for every workbook constant, seeded into Postgres at bootstrap.
- `WillApp.Server/Controllers/EstateCalculator/EstateCalculatorController.cs` — `[Authorize]` controller: `Calculate` (stateless), `Save`/`Get`/`List` (persisted, record-authorized).
- `willapp-client-master/.../Pages/EstateCalculatorPage.razor(.cs)` — 14-section input form + results panel, following the workbook's visual section order.
- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate5B2CTests.cs` — 50 new behavioural tests (212 total in the suite; 162 baseline preserved).
- `Will-Server-master/WillApp.Server.CalculatorParityCli/` — offline CLI wrapping the exact same engine, used by the Excel-COM parity harness.
- `RECOVERY_GATE5B2C/excel_com_parity_harness.ps1` — drives Excel COM against a temp copy of the workbook across 12 synthetic scenarios (648 cell comparisons).

## Results at a glance

| Check | Result |
| --- | --- |
| Baseline tests preserved | 162/162 (1 assertion updated for the additive table-count change, not deleted — see `17_UNIT_TEST_RESULTS.md`) |
| New Gate 5B2C tests | 50/50 passing |
| Total test suite | 212/212 passing |
| Excel-COM parity comparisons | 647/648 exact or within-tolerance match |
| Non-matching comparison | 1 — `J6` (MIB difference) for the synthetic "Unlimited" plan, caused by IEEE-754 double-precision loss in Excel's own storage of the `9E+21` literal, not an engine defect. See `16_PARITY_RESULTS.md`. |
| Fresh database bootstrap | Verified against a disposable Postgres 16 container — `/readyz` 200, ruleset seeded correctly |
| Idempotent re-run | Verified — second bootstrap against the same database produced no duplicate rows and no errors |
| Workbook modified or committed | **No** — read-only Excel COM access via a temp copy, deleted after every run; workbook remains gitignored |

## Non-negotiable boundaries honoured

- Stayed on .NET 8 / Blazor WASM / ASP.NET Core / EF Core / PostgreSQL / Keycloak — no second ORM, identity system, or frontend framework.
- Server-side authoritative; client is presentation only.
- `decimal` for all persisted money; `double` isolated to `ExcelPv.cs` only, with explicit conversion at entry/exit and workbook-parity rounding.
- All 162 baseline tests preserved (1 assertion count updated for the legitimate additive schema change).
- Workbook quirks preserved with documentation, not "fixed" — see `06_QUIRKS_PRESERVED.md`.
- Estate Duty and Capital Gains Tax remain manual inputs, never calculated.
- ILB is never displayed anywhere in the response DTO or UI.
- No staging, AWS S3, production SMTP, identity-manager, historical Postgres/Keycloak enabled.
- Only synthetic customer/estate data used throughout (Excel-COM scenarios, Keycloak test user, database probe).
- No legal/financial/tax advice claim anywhere in the UI — explicit disclaimer banner instead.
- Gate 5B2D / 5C not started.

## Document index

See the numbered files `01`–`23` in this folder for full detail on every area listed above.
