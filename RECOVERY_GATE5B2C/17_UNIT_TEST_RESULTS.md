# 17 — Unit Test Results

## Baseline preservation

| | Before this gate | After this gate |
| --- | --- | --- |
| Total tests | 162 | 212 |
| Baseline tests preserved | — | 162 (161 unchanged + 1 assertion updated, none deleted) |
| New Gate 5B2C tests | — | 50 |

Verified via `dotnet test WillApp.Server.RecoveryTests/WillApp.Server.RecoveryTests.csproj
--list-tests` before any code changes (162), then `dotnet test` after all changes (212 passed, 0
failed).

## The one baseline assertion that needed updating

`RecoveryGate3ATests.EfModelContainsCompleteRecoveryTableSet` hardcodes the exact set and count of
tables in the EF model. This gate's 5 new tables (additive schema, see `08_MIGRATION_AND_SCHEMA.md`)
legitimately changed that count from 31 to 36. The test was updated to include the 5 new table
names and the new count — the same kind of update every prior gate that added tables
(5B2A, 5B2B, 5B2AB) required to this same test. No assertion was weakened, relaxed, or removed;
the test still asserts an exact, closed set.

## New tests: `RecoveryGate5B2CTests.cs` (50 tests)

Behavioural — every test instantiates `EstateCalculatorInput`, calls
`EstateCalculatorEngine.Calculate`, and asserts exact `decimal` output values. No source-text
scanning.

| Group | Count | Coverage |
| --- | --- | --- |
| Ruleset fingerprint / seven parity decisions | 5 | SHA-256, negative trust rate, EOP Classic `D54` not `E54`, Unlimited MIB literal, Feeplan Classic `Mib = null` |
| Master fee (`G13`/`G14`) | 2 (1 is a 9-case `Theory`) | Every boundary from the gate prompt's § B: zero, below/at/above R250k, below/at/above R400k, at/above the R7,000 cap |
| Conveyancing (`F30`) | 2 (1 is an 11-case `Theory`) | Zero, flat-fee branch, all 4 bands at their lower bound and mid-band, one fractional value |
| Trust (`F50`, `ExcelPv`) | 5 | `ExcelPv` at `rate=0` and a known-good positive-rate annuity check (independent of the workbook's own rate); not-selected, zero-capital, zero-term, and a representative scenario wired-consistency check |
| Plan resolution (`J4`/`K4`/`L4`) | 3 (1 is a 6-case `Theory`) | All 6 static plans, Unlimited's decimal-overflow-safety, Feeplan Classic's dynamic 90% |
| Medical Aid (`H44`/`H63`/`J17`) | 3 | Calculated-but-excluded, exactly as the gate prompt's Medical Aid boundary requires |
| Disbursement total shape (`G63`/`K5`) | 1 | Always mathematically equal despite different SUM shapes |
| EOP extenders / life cover | 3 | Partial-selection sums, full debt/tax life-cover-need arithmetic, life-cover-difference |
| Estate Duty / CGT manual mirrors | 1 | Verbatim passthrough, never calculated |
| Executor remuneration / blank-input defaults | 2 | `E14`/`E16` alias behaviour, fully-blank input produces all-zero output |

## Full suite result

```
Passed!  - Failed: 0, Passed: 212, Skipped: 0, Total: 212, Duration: ~2s
```

`dotnet build` for `WillApp.Server.csproj`, `WillApp.Client.csproj`,
`WillApp.Server.RecoveryTests.csproj`, and `WillApp.Server.CalculatorParityCli.csproj` all
succeed with 0 errors (pre-existing warning counts unchanged in files this gate didn't touch; new
files introduce only the same nullable-navigation-property warning style already present
throughout the existing `DataAccess/Entities/` folder).
