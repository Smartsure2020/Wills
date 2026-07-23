# 06 — Workbook Quirks Preserved (Q1–Q17)

Source: `RECOVERY_GATE5B2C_HANDOFF/05_QUIRKS_AND_HAZARDS.md`. Every quirk was preserved, not
"fixed." This file records where each one lives in the implementation and how it's guarded against
regression.

| # | Quirk | Where preserved | Regression guard |
| --- | --- | --- | --- |
| Q1 | Medical Aid calculated, excluded from `H63`/`J17` | `CashLiabilityRules.cs`, `LifeCoverRules.cs` | 3 unit tests + Excel-COM scenario |
| Q2 | Trust has 3 formulas, 2 decoy | Only `Data!I53`'s formula implemented; `D52`/`Sheet1` never referenced in code | Code review — no `D52` or `Sheet1` symbol exists anywhere in `Calculator/` |
| Q3 | Trust discount rate is negative | `TrustDiscountRate = -0.021143604168843876m`, no sign-guard in `ExcelPv.Pv` | `TrustDiscountRateIsPreservedNegativeAndUnrounded` test; `ExcelPv` handles negative rates unconditionally |
| Q4 | Unlimited MIB = `9e21`, decimal-representable but arithmetic-hazardous | Stored as literal `9000000000000000000000m`; UI renders "Unlimited" instead of the raw number (see `12_BLAZOR_UI.md`) | `UnlimitedPlanMibArithmeticDoesNotOverflowDecimal` test; documented, expected parity delta in `16_PARITY_RESULTS.md` |
| Q5 | `E14`/`E16` estate-value alias | Only `EstateValue` (`E14`) is an input; `ExecutorRemuneration` reads it directly (`E16` is never a separate property) | `ExecutorRemunerationIsEstateValueTimesFourPointZeroTwoFivePercent` test |
| Q6 | Two mathematically identical Total Disbursements formulas (`G63`/`K5`) | `DisbursementRules.TotalDisbursements` and `PlanRules.WhatINeedDisbursements` are two separate methods, each shaped like the workbook's own SUM ranges | `TotalDisbursementsAndWhatINeedDisbursementsAreAlwaysEqual` test |
| Q7 | `E52`/`H52` both mirror `E29` | No `E52` input exists; `OutstandingBond_H52` is derived directly from `TotalOutstandingBond` | Contract documented in `05_INPUT_OUTPUT_CONTRACT.md` |
| Q8 | `E58` blank header row skipped in `J17` | `LifeCoverRules.LifeCoverNeed` parameter list matches the workbook's exact E52..E57 + E59 + E60 range | `LifeCoverNeedSumsDebtEstateDutyAndCgtButNotMedicalAid` test |
| Q9 | `Data!F77:K78` `#DIV/0!` scaffolding | Not implemented anywhere | N/A — absence is the preservation |
| Q10 | Conveyancing low-band flat-fee guard | `FeeRules.Conveyancing`'s `if (TotalPropertyValue < secondBand.LowerBound)` branch | 11-case `Theory` test spanning all bands + the flat-fee branch; 3 Excel-COM conveyancing scenarios |
| Q11 | Blank vs zero semantics | All numeric inputs default to `0m`; all Yes/No inputs are plain `bool` (client canonicalizes) | `FullyBlankInputProducesAllZeroOutputsExceptRulesetMetadata` test |
| Q12 | `E14=0` still yields `G14=0` (not negative) | `Math.Max(raw, 0m)` guard in `MasterFeeHighBand` | `MasterFeeHighBandMatchesWorkbookFormulaAcrossAllBoundaries(0, 0)` case |
| Q13 | Plan VLOOKUP skips ILB (column 3) | `EstateCalculatorPlanValues.Ilb` exists in the ruleset for completeness but has no corresponding output DTO property | Code review — `EstateCalculatorOutput` has no ILB field |
| Q14 | Cached workbook values are structural evidence, not parity references | Parity references came from driving Excel COM with real synthetic scenarios, not from the manifest's cached values | `15_EXCEL_COM_PARITY_HARNESS.md` |
| Q15 | Workbook formula whitespace is inconsistent | Not mirrored in C# (irrelevant to computed values); workbook cell comments quote the raw formula text verbatim for traceability | N/A |
| Q16 | Conveyancing literal `"Yes"` instead of `ChoiceName` | Noted in `FeeRules.Conveyancing`'s comment; behaviourally identical to every other gate since `ChoiceName == "Yes"` | N/A — no behavioural difference to test |
| Q17 | Feeplan Classic MIB is live, not static | `Plans[FeeplanClassic].Mib = null`; `PlanRules.PlanMib` computes it from the live fee total | `FeeplanClassicMibIsNinetyPercentOfTheLiveFeeTotalNotAStoredValue` test; Excel-COM scenario |

No quirk was "corrected." Every naïve fix the handoff bundle warned against (folding H44 into H63,
substituting the positive Sheet1 rate, unifying G63/K5, reducing Unlimited to a smaller number,
adding E58 into the J17 sum) was checked against and confirmed absent from the implementation.
