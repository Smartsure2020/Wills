# 04 — Engine Architecture

## Namespace layout (as built — see `06_SUGGESTED_IMPLEMENTATION_MAP.md` in the handoff bundle
## for the non-binding proposal this deviates from, and the note on deviations below)

```
Will-Server-master/WillApp.Server/Calculator/
    PlanCode.cs                          -- enum, ordinal-matches Data!C5:C12 dropdown order
    EstateCalculatorTariffCode.cs        -- stable string keys into the ruleset's tariff dictionary
    EstateCalculatorRulesetSnapshot.cs   -- ConveyanceBand, EstateCalculatorPlanValues, the snapshot record itself
    EstateCalculatorInput.cs             -- request DTO, 1:1 with 04_INPUT_OUTPUT_CONTRACT.md § Inputs
    EstateCalculatorOutput.cs            -- response DTO, 1:1 with 04_INPUT_OUTPUT_CONTRACT.md § Outputs
    EstateCalculatorEngine.cs            -- pure static Calculate(input, ruleset) orchestrator
    EstateCalculatorRulesetLoader.cs     -- reconstructs a snapshot from the DB rows the bootstrap seeded
    Excel/
        ExcelPv.cs                       -- the ONE double boundary (Data!I53 / Calculator!F50)
        ExcelMath.cs                     -- RoundUp (away-from-zero) + approximate-match conveyance band lookup
    LineItems/
        FeeRules.cs                      -- F16, F30, F50, F63
        DisbursementRules.cs             -- G6/G7/G9/G10/G13/G14/G19-21/G24/G25/G31-35/G38/G40/G45/G46/G63
        CashLiabilityRules.cs            -- H41-44/H52-57/H59/H60/H63
        PlanRules.cs                     -- J4/K4/L4, J5/K5, J6/K6, K7-13
        LifeCoverRules.cs                -- J17, J19

Will-Server-master/WillApp.Server/DataAccess/Entities/
    EstateCalculatorRuleset.cs, EstateCalculatorRulesetTariff.cs, EstateCalculatorRulesetPlan.cs,
    EstateCalculatorRulesetConveyanceBand.cs, EstateCalculationSnapshot.cs

Will-Server-master/WillApp.Server/DataAccess/Recovery/
    EstateCalculatorRulesetV1Catalog.cs  -- single source of truth for every workbook constant
    EstateCalculatorRulesetGuard.cs      -- immutability guard (mirrors ChecklistTemplateGuard)

Will-Server-master/WillApp.Server/DataAccess/Schema/
    Migration_Gate5B2C.sql

Will-Server-master/WillApp.Server/Controllers/EstateCalculator/
    EstateCalculatorController.cs, EstateCalculatorSaveRequest.cs, EstateCalculatorSnapshotResponse.cs

willapp-client-master/WillApp.Client/Pages/
    EstateCalculatorPage.razor, EstateCalculatorPage.razor.cs

willapp-client-master/WillApp.Client/Core/Models/EstateCalculatorModels.cs
willapp-client-master/WillApp.Client/Core/Http/IEstateCalculatorRestService.cs

Will-Server-master/WillApp.Server.CalculatorParityCli/
    Program.cs                           -- offline JSON-in/JSON-out wrapper around the engine, used by the parity harness

Will-Server-master/WillApp.Server.RecoveryTests/
    RecoveryGate5B2CTests.cs             -- 50 behavioural tests
```

## Deviations from the handoff bundle's suggested map, and why

- **Fewer `LineItems` files (5 instead of ~14).** The suggested map split every formula group into
  its own file (`MasterFeeRules.cs`, `ConveyancingRules.cs`, `TrustRules.cs`, `PlanRules.cs`,
  `EopExtenderRules.cs`, etc). This gate grouped them by workbook *column* instead (Fees,
  Disbursements, Cash Liability, Plan, Life Cover) — five cohesive files instead of fourteen thin
  ones, each still carrying per-method workbook-cell comments. Same traceability, less file-count
  overhead.
- **`EstateCalculatorRulesetLoader` instead of loading directly in the controller.** Keeps the
  DB-row → `EstateCalculatorRulesetSnapshot` reconstruction in one tested, reusable place rather
  than inline in `EstateCalculatorController`.
- **`WillApp.Server.CalculatorParityCli` is new** (not in the suggested map at all). The suggested
  map didn't specify how PowerShell would invoke the C# engine for parity comparison; this gate
  added a tiny, single-purpose console project (stdin JSON in, stdout JSON out) so the Excel-COM
  harness can shell out to the *exact* production engine without needing a running API/DB.
- **No separate `EstateCalculatorSavedListPage.razor`.** The suggested map proposed a dedicated
  saved-calculations list page; this gate folded the saved-snapshot list into the main calculator
  page's optional "Save" flow instead, to keep the UI surface proportional to what the gate
  actually needs. `GET /api/EstateCalculator/List` still exists server-side for future UI use.

## Excel-compat function boundaries (unchanged from the suggested map)

| Excel function | C# reproduction |
| --- | --- |
| `IF(cond, a, b)` | `cond ? a : b` |
| `AND(a, b)` | `a && b` |
| `SUM(range)` | plain `+` over named locals (the engine never has a real "range", each visible row is a named variable) |
| `MIN`/`MAX` | `Math.Min`/`Math.Max` on `decimal` |
| Exact `VLOOKUP(key, table, col, FALSE)` | `Dictionary<PlanCode, EstateCalculatorPlanValues>` lookup |
| Approximate `VLOOKUP(key, table, col, TRUE)` | `ExcelMath.FindConveyanceBand` — largest lower-bound ≤ key |
| `ROUNDUP(value, 0)` | `ExcelMath.RoundUp` — away-from-zero ceiling |
| `PV(rate, nper, pmt, fv, type)` | `ExcelPv.Pv` — the one `double` boundary |

Every other calculation stays in `decimal` end to end, per the gate's non-negotiable boundary #5.
