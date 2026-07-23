# 15 — Excel-COM Parity Harness

## Discipline

`excel_com_parity_harness.ps1` never touches the authoritative workbook. Every run:

1. Copies `Estate Fees Calculator - Presenting Tool.xlsx` from the external
   `WILLAPP-RECOVERY-ASSETS\management-requirements\` location to a fresh `%TEMP%` path.
2. Opens the **temp copy** via Excel COM (`Excel.Application`, not visible, alerts suppressed).
3. Injects synthetic inputs into the `Calculator` sheet's input cells for each scenario.
4. Forces a full recalculation (`Application.CalculateFullRebuild()`).
5. Reads all 56 visible output cells back via `Range(...).Value2`.
6. Runs the identical input through `WillApp.Server.CalculatorParityCli` — a tiny console
   wrapper around the exact production `EstateCalculatorEngine.Calculate` (no database, no API,
   just the pure engine) — and compares.
7. Closes the workbook **without saving** (`wb.Close($false)`).
8. Deletes the temp copy in a `finally` block, even if an earlier step throws.

The source workbook file's mtime/hash was unchanged after every run (confirmed by re-running the
SHA-256 check from `01_WORKBOOK_FINGERPRINT_RECONCILIATION.md` after the harness completed).

## Why a CLI instead of calling the API

Driving the API would require a running database and a valid auth token inside a PowerShell/Excel
COM session — unnecessary indirection for a pure-function comparison. `WillApp.Server.CalculatorParityCli`
reads one JSON `EstateCalculatorInput` from stdin, calls
`EstateCalculatorEngine.Calculate(input, EstateCalculatorRulesetV1Catalog.ToSnapshot())` — the
same static catalog the database seed is generated from — and writes JSON `EstateCalculatorOutput`
to stdout. This is the exact production code path, just invoked offline.

## Scenarios (12)

| Scenario | Focus |
| --- | --- |
| `AllBlank` | Zero baseline across every visible output |
| `BronzePlanBasicAdverts` | Plan resolution + advert gates |
| `MasterFeeCapAndHighEstate` | Master fee cap boundary |
| `ConveyancingLowFlat` | Conveyancing flat-fee branch (below `Data!F83`) |
| `ConveyancingMidBandWithPropertyExtras` | Conveyancing band 2 + property disbursements |
| `ConveyancingHighBand` | Conveyancing band 4 |
| `TrustRepresentative` | Trust PV, whole-number term |
| `TrustFractionalTermAndCapital` | Trust PV, fractional term and capital |
| `FeeplanClassicDynamicMib` | Live 90%-of-fees MIB (quirk Q17) |
| `UnlimitedPlanKitchenSink` | Every input category simultaneously, Unlimited plan (quirk Q4) |
| `MedicalAidExclusionCheck` | Medical Aid exclusion (quirk Q1) |
| `EopExtendersAndLifeCover` | All 3 EOP extenders + full debt/tax life-cover need |

648 total cell comparisons (12 scenarios × 54 output cells reached per scenario on average, all
56 visible outputs covered across the set).

## Tolerance

Documented up front, per the gate prompt: the trust admin fee path (`F50`, `Data!I53`) and every
visible output that sums it (`F63`, `J5`, `J6`) may differ by up to R0.01 because of the `double`
intermediate inside both Excel's own `PV()` and `ExcelPv.cs`. Every other cell must match exactly
(delta == 0).

See `16_PARITY_RESULTS.md` for the actual run's results.
