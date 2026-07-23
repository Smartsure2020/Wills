# 03 — The Seven Critical Parity Decisions, As Implemented

Source: `RECOVERY_GATE5B2C_HANDOFF/03_VISIBLE_CALCULATION_PATH.md`. Each decision below states
where it is implemented and how it was verified.

## A. Trust reads `Data!I53`, not `Data!D52` or `Sheet1!F1`

**Implemented**: `WillApp.Server/Calculator/LineItems/FeeRules.cs` → `TrustAdminFees(...)` calls
`ExcelPv.Pv(ruleset.TrustDiscountRate, input.TrustTermYears, -annualPayment, 0m, 0)`. Neither
`Data!D52`'s closed-form alternative nor `Sheet1`'s iterative table is referenced anywhere in the
codebase.

**Verified**: `RecoveryGate5B2CTests.TrustAdminFeesForARepresentativeScenarioMatchesTheWiredPvFormula`
(unit) and the `TrustRepresentative` / `TrustFractionalTermAndCapital` Excel-COM parity scenarios
(within R0.01 tolerance — see `16_PARITY_RESULTS.md`).

## B. Discount rate = `-0.021143604168843876` verbatim

**Implemented**: `EstateCalculatorRulesetV1Catalog.TrustDiscountRate = -0.021143604168843876m`,
stored on `estate_calculator_ruleset.trust_discount_rate numeric(19,18)` — full precision, no
rounding.

**Verified**: `RecoveryGate5B2CTests.TrustDiscountRateIsPreservedNegativeAndUnrounded`; confirmed
in the seeded database via `psql` during the migration probe (`18_DATABASE_MIGRATION_VERIFICATION.md`).

## C. EOP Classic reads `Data!D54 = 107724`, not `Data!E54 = 107726`

**Implemented**: `EstateCalculatorRulesetV1Catalog.Tariffs` stores only `EOP_CLASSIC = 107724`
with `SourceCell = "Data!D54 (NOT the adjacent E54=107726)"`. `E54` is never read anywhere.

**Verified**: `RecoveryGate5B2CTests.EopClassicTariffReadsD54NotTheAdjacentE54`; every Excel-COM
parity scenario with `EopClassic = true` matched exactly.

## D. Medical Aid calculated but excluded from `H63` and `J17`

**Implemented**: `CashLiabilityRules.MedicalAidProvision(...)` populates `H44`;
`CashLiabilityRules.TotalCashLiability(...)` and `LifeCoverRules.LifeCoverNeed(...)` both take an
explicit parameter list that never includes `h44`.

**Verified**: Three dedicated unit tests
(`MedicalAidProvisionIsCalculatedWhenSelected`, `TotalCashLiabilityExcludesMedicalAidEvenWhenSelected`,
`LifeCoverNeedExcludesMedicalAidEvenWhenSelected`); the `MedicalAidExclusionCheck` Excel-COM
parity scenario.

## E. Master fee two-band structure, cap on the high band only

**Implemented**: `DisbursementRules.MasterFeeMiddleBand` (plain Yes/No gate, `G13`) and
`DisbursementRules.MasterFeeHighBand` (value-driven, capped at 7000, `G14`) are two separate
methods; the engine adds both into `G63`/`K5` — never merged into one line item.

**Verified**: 9-boundary `Theory` test `MasterFeeHighBandMatchesWorkbookFormulaAcrossAllBoundaries`;
the `MasterFeeCapAndHighEstate` Excel-COM parity scenario.

## F. Feeplan Classic MIB = live `J5*90%`

**Implemented**: `EstateCalculatorRulesetV1Catalog.Plans` stores `Mib = null` for
`PlanCode.FeeplanClassic`; `PlanRules.PlanMib(...)` special-cases that plan to compute
`Math.Round(totalFees_J5 * ruleset.Tariff(FEEPLAN_CLASSIC_MIB_PERCENT), 2, AwayFromZero)` instead
of reading a stored value.

**Verified**: `RecoveryGate5B2CTests.FeeplanClassicMibIsNinetyPercentOfTheLiveFeeTotalNotAStoredValue`;
the `FeeplanClassicDynamicMib` Excel-COM parity scenario.

## G. Estate Duty and CGT are manual, never calculated

**Implemented**: `CashLiabilityRules.EstateDuty`/`CapitalGainsTax` are plain mirrors of the input;
no formula, no tax-rate table, anywhere in the codebase.

**Verified**: `RecoveryGate5B2CTests.EstateDutyAndCapitalGainsTaxAreMirroredVerbatimNeverCalculated`;
every Excel-COM parity scenario with non-zero `EstateDuty`/`CapitalGainsTax` inputs matched exactly.
