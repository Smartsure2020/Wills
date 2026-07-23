using WillApp.Server.Calculator;
using WillApp.Server.Calculator.Excel;
using WillApp.Server.DataAccess.Recovery;

namespace WillApp.Server.RecoveryTests;

public sealed class RecoveryGate5B2CTests
{
    private static readonly EstateCalculatorRulesetSnapshot Ruleset = EstateCalculatorRulesetV1Catalog.ToSnapshot();

    // A fully-blank baseline input -- every Yes/No false, every number zero, Coreplan selected.
    // Individual tests start from this and override only the fields under test, matching the
    // workbook's blank-input = zero/not-selected semantics (quirk Q11).
    private static EstateCalculatorInput Blank(PlanCode plan = PlanCode.Coreplan) => new(
        Plan: plan,
        CreditorGazetteAdvert: false, CreditorNewspaperAdvert: false,
        LdGazetteAdvert: false, LdNewspaperAdvert: false,
        MasterFeeMiddleBand: false, EstateValue: 0m,
        VehicleCount: 0, LicenceDiskRenewals: false, NatisDuplicate: false, VehicleValuations: false,
        RunFirearmReport: false, FirearmStorageMonths: 0,
        PropertyCount: 0, TotalPropertyValue: 0m, TotalOutstandingBond: 0m,
        Conveyancing: false, AttorneyDisbursements: false, RatesAndTaxClearances: false,
        LevyClearances: false, PropertyValuation: false, BondCancellationFees: false,
        BusinessCount: 0, BusinessValuation: false,
        ProvisionalTaxPractitioner: false, CellphoneProvision: false, MultichoiceProvision: false,
        ProvisionalIncomeTax: false, MedicalAidProvision: false, BespokeExecutorServices: false, OtherProvisions: false,
        TrustCapital: 0m, TrustTermYears: 0m, TrustSelected: false,
        HomeLoans: 0m, CarFinancing: 0m, ShortTermLoans: 0m, CreditCard: 0m, ClothingAccounts: 0m,
        EstateDuty: 0m, CapitalGainsTax: 0m,
        EopLight: false, EopClassic: false, EopPremium: false,
        ExistingLifeCover: 0m);

    // ------------------------------------------------------------------
    // Ruleset fingerprint and the seven critical parity decisions
    // ------------------------------------------------------------------

    [Fact]
    public void RulesetCatalogRecordsTheVerifiedWorkbookSha256()
    {
        Assert.Equal("daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df", EstateCalculatorRulesetV1Catalog.WorkbookSha256);
        Assert.Equal("ESTATE_FEE_V1", EstateCalculatorRulesetV1Catalog.RulesetCode);
        Assert.Equal(1, EstateCalculatorRulesetV1Catalog.RulesetVersion);
    }

    [Fact]
    public void TrustDiscountRateIsPreservedNegativeAndUnrounded()
    {
        // RECOVERY_GATE5B2C_HANDOFF/03 § B and 05 quirk Q3 -- must not be "corrected" to positive.
        Assert.Equal(-0.021143604168843876m, EstateCalculatorRulesetV1Catalog.TrustDiscountRate);
        Assert.True(EstateCalculatorRulesetV1Catalog.TrustDiscountRate < 0m);
    }

    [Fact]
    public void EopClassicTariffReadsD54NotTheAdjacentE54()
    {
        // RECOVERY_GATE5B2C_HANDOFF/03 § C -- Data!D54=107724, NOT Data!E54=107726.
        Assert.Equal(107724m, Ruleset.Tariff(EstateCalculatorTariffCode.EopClassic));
    }

    [Fact]
    public void UnlimitedPlanMibIsTheFullNineTimesTenToTheTwentyOneValue()
    {
        // Quirk Q4 -- decimal-representable, must never be reduced to a "safe" smaller number.
        Assert.Equal(9000000000000000000000m, Ruleset.Plans[PlanCode.Unlimited].Mib);
    }

    [Fact]
    public void FeeplanClassicHasNoStaticMibStoredInTheRuleset()
    {
        // Quirk Q17 -- Data!D6 is a live formula (Calculator!J5*90%), never a stored number.
        Assert.Null(Ruleset.Plans[PlanCode.FeeplanClassic].Mib);
    }

    // ------------------------------------------------------------------
    // Master fee (Calculator!G13, G14) -- 9 boundaries per the gate prompt
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(0, 0)]           // zero
    [InlineData(50000, 0)]       // < R250k -> negative raw, clamped to 0
    [InlineData(250000, 0)]      // = R250k -> still negative raw, clamped to 0
    [InlineData(300000, 0)]      // > R250k, < R400k -> still negative raw, clamped to 0
    [InlineData(400000, 0)]      // = R400k threshold -> raw exactly 0
    [InlineData(450000, 100)]    // > R400k -> raw positive, below cap
    [InlineData(3900000, 7000)]  // exactly at the cap threshold
    [InlineData(5000000, 7000)]  // > cap threshold -> clamped to 7000
    [InlineData(10000000, 7000)] // far above cap -> still clamped to 7000
    public void MasterFeeHighBandMatchesWorkbookFormulaAcrossAllBoundaries(decimal estateValue, decimal expected)
    {
        var input = Blank() with { EstateValue = estateValue };
        var output = EstateCalculatorEngine.Calculate(input, Ruleset);
        Assert.Equal(expected, output.MasterFeeHighBand_G14);
    }

    [Fact]
    public void MasterFeeMiddleBandIsAPlainYesNoGateIndependentOfEstateValue()
    {
        var yes = EstateCalculatorEngine.Calculate(Blank() with { MasterFeeMiddleBand = true, EstateValue = 10_000_000m }, Ruleset);
        Assert.Equal(600m, yes.MasterFeeMiddleBand_G13);

        var no = EstateCalculatorEngine.Calculate(Blank() with { MasterFeeMiddleBand = false, EstateValue = 10_000_000m }, Ruleset);
        Assert.Equal(0m, no.MasterFeeMiddleBand_G13);
    }

    // ------------------------------------------------------------------
    // Conveyancing (Calculator!F30) -- bands at R100k/R500k/R1m/R5m plus zero and fractional
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(0, 0)]                  // zero property value -> guard fails, 0
    [InlineData(50000, 5710)]           // below Data!F83 (100000) -> flat Data!G82 base fee
    [InlineData(100000, 5710)]          // exactly band 1 lower bound, 0 increments
    [InlineData(150000, 6620)]          // band 1, 1 increment: 910*1+5710
    [InlineData(500000, 12990)]         // exactly band 2 lower bound, 0 increments
    [InlineData(600000, 14750)]         // band 2, 1 increment: 1760*1+12990
    [InlineData(1000000, 21790)]        // exactly band 3 lower bound, 0 increments
    [InlineData(1500000, 27070)]        // band 3, ROUNDUP(2.5)=3 increments: 1760*3+21790
    [InlineData(5000000, 56990)]        // exactly band 4 lower bound, 0 increments
    [InlineData(6000000, 61430)]        // band 4, 1 increment: 4440*1+56990
    [InlineData(123456.78, 6620)]       // fractional, band 1, ROUNDUP(0.469...)=1 increment
    public void ConveyancingMatchesWorkbookFormulaAcrossAllBandsAndFractionalValues(decimal propertyValue, decimal expected)
    {
        var input = Blank() with { Conveyancing = true, TotalPropertyValue = propertyValue };
        var output = EstateCalculatorEngine.Calculate(input, Ruleset);
        Assert.Equal(expected, output.Conveyancing_F30);
    }

    [Fact]
    public void ConveyancingIsZeroWhenNotSelectedRegardlessOfPropertyValue()
    {
        var output = EstateCalculatorEngine.Calculate(Blank() with { Conveyancing = false, TotalPropertyValue = 2_000_000m }, Ruleset);
        Assert.Equal(0m, output.Conveyancing_F30);
    }

    // ------------------------------------------------------------------
    // Trust (Calculator!F50, Data!I53) -- the PV double boundary
    // ------------------------------------------------------------------

    [Fact]
    public void ExcelPvMatchesTheStandardAnnuityFormulaAtAZeroRate()
    {
        // r == 0 branch: pv = -(pmt*nper) - fv
        var pv = ExcelPv.Pv(rate: 0m, nper: 10m, pmt: -100m, fv: 0m, type: 0);
        Assert.Equal(1000m, pv);
    }

    [Fact]
    public void ExcelPvMatchesTheStandardAnnuityFormulaAtAPositiveRate()
    {
        // Known-good closed-form check, independent of the workbook's trust rate:
        // PV = pmt * (1-(1+r)^-n)/r = 100 * (1-1.05^-10)/0.05 ~= 772.17
        var pv = ExcelPv.Pv(rate: 0.05m, nper: 10m, pmt: -100m, fv: 0m, type: 0);
        Assert.Equal(772.17m, pv);
    }

    [Fact]
    public void TrustAdminFeesIsZeroWhenNotSelected()
    {
        var output = EstateCalculatorEngine.Calculate(Blank() with { TrustSelected = true, TrustCapital = 0m, TrustTermYears = 0m }, Ruleset);
        Assert.Equal(0m, output.TrustAdminFees_F50);

        var notSelected = EstateCalculatorEngine.Calculate(Blank() with { TrustSelected = false, TrustCapital = 5_000_000m, TrustTermYears = 15m }, Ruleset);
        Assert.Equal(0m, notSelected.TrustAdminFees_F50);
    }

    [Fact]
    public void TrustAdminFeesIsZeroWhenCapitalIsZeroEvenIfSelectedWithATerm()
    {
        var output = EstateCalculatorEngine.Calculate(Blank() with { TrustSelected = true, TrustCapital = 0m, TrustTermYears = 10m }, Ruleset);
        Assert.Equal(0m, output.TrustAdminFees_F50);
    }

    [Fact]
    public void TrustAdminFeesIsZeroWhenTermIsZeroEvenIfSelectedWithCapital()
    {
        var output = EstateCalculatorEngine.Calculate(Blank() with { TrustSelected = true, TrustCapital = 1_000_000m, TrustTermYears = 0m }, Ruleset);
        Assert.Equal(0m, output.TrustAdminFees_F50);
    }

    [Fact]
    public void TrustAdminFeesForARepresentativeScenarioMatchesTheWiredPvFormula()
    {
        // Behavioural consistency check: the engine's trust rule must be exactly
        // ExcelPv.Pv(rate, term, -(capital * adminPercent/100), 0, 0) -- the ONLY trust formula
        // reached by any visible output (RECOVERY_GATE5B2C_HANDOFF/03 § A). The Excel-COM parity
        // harness (RECOVERY_GATE5B2C/) independently verifies this against the live workbook with
        // a R0.01 tolerance.
        var input = Blank() with { TrustSelected = true, TrustCapital = 1_000_000m, TrustTermYears = 10m };
        var output = EstateCalculatorEngine.Calculate(input, Ruleset);

        var annualPayment = 1_000_000m * Ruleset.TrustAdminFeePercent / 100m;
        var expected = ExcelPv.Pv(Ruleset.TrustDiscountRate, 10m, -annualPayment, 0m, 0);

        Assert.Equal(expected, output.TrustAdminFees_F50);
    }

    // ------------------------------------------------------------------
    // Plan resolution (Calculator!J4/K4/L4) -- all 8 plans + Feeplan Classic dynamic MIB
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(PlanCode.Coreplan, 0, 0, 0)]
    [InlineData(PlanCode.Bronze, 149620, 9576, 0)]
    [InlineData(PlanCode.Silver, 299240, 35909, 0)]
    [InlineData(PlanCode.Gold, 897719, 35909, 565136)]
    [InlineData(PlanCode.Platinum, 1795437, 35909, 1130272)]
    [InlineData(PlanCode.Diamond, 3590874, 35909, 1695408)]
    public void PlanValuesMatchTheRulesetForEveryStaticPlan(PlanCode plan, decimal expectedMib, decimal expectedEop, decimal expectedGap)
    {
        var output = EstateCalculatorEngine.Calculate(Blank(plan), Ruleset);
        Assert.Equal(expectedMib, output.PlanMib_J4);
        Assert.Equal(expectedEop, output.PlanEop_K4);
        Assert.Equal(expectedGap, output.PlanGap_L4);
    }

    [Fact]
    public void UnlimitedPlanMibArithmeticDoesNotOverflowDecimal()
    {
        // Quirk Q4 -- J6 = J4 - J5 must not throw even though J4 is 9e21.
        var input = Blank(PlanCode.Unlimited) with { EstateValue = 1_000_000m };
        var output = EstateCalculatorEngine.Calculate(input, Ruleset);

        Assert.Equal(9000000000000000000000m, output.PlanMib_J4);
        Assert.Equal(35909m, output.PlanEop_K4);
        Assert.Equal(1695408m, output.PlanGap_L4);
        Assert.Equal(output.PlanMib_J4 - output.WhatINeedFees_J5, output.MibDifference_J6);
    }

    [Fact]
    public void FeeplanClassicMibIsNinetyPercentOfTheLiveFeeTotalNotAStoredValue()
    {
        // Quirk Q17 -- Data!D6 = Calculator!J5*90%.
        var input = Blank(PlanCode.FeeplanClassic) with { EstateValue = 1_000_000m }; // drives F16/J5
        var output = EstateCalculatorEngine.Calculate(input, Ruleset);

        var expectedFees = output.WhatINeedFees_J5;
        Assert.Equal(Math.Round(expectedFees * 0.90m, 2, MidpointRounding.AwayFromZero), output.PlanMib_J4);
    }

    // ------------------------------------------------------------------
    // Medical Aid (Calculator!H44) -- calculated but excluded from H63 and J17 (quirk Q1)
    // ------------------------------------------------------------------

    [Fact]
    public void MedicalAidProvisionIsCalculatedWhenSelected()
    {
        var output = EstateCalculatorEngine.Calculate(Blank() with { MedicalAidProvision = true }, Ruleset);
        Assert.Equal(8000m, output.MedicalAidProvision_H44);
    }

    [Fact]
    public void TotalCashLiabilityExcludesMedicalAidEvenWhenSelected()
    {
        var withoutMedicalAid = EstateCalculatorEngine.Calculate(Blank() with { CellphoneProvision = true }, Ruleset);
        var withMedicalAid = EstateCalculatorEngine.Calculate(Blank() with { CellphoneProvision = true, MedicalAidProvision = true }, Ruleset);

        Assert.Equal(withoutMedicalAid.TotalCashLiability_H63, withMedicalAid.TotalCashLiability_H63);
        Assert.Equal(8000m, withMedicalAid.MedicalAidProvision_H44);
    }

    [Fact]
    public void LifeCoverNeedExcludesMedicalAidEvenWhenSelected()
    {
        var withoutMedicalAid = EstateCalculatorEngine.Calculate(Blank() with { CellphoneProvision = true }, Ruleset);
        var withMedicalAid = EstateCalculatorEngine.Calculate(Blank() with { CellphoneProvision = true, MedicalAidProvision = true }, Ruleset);

        Assert.Equal(withoutMedicalAid.LifeCoverNeed_J17, withMedicalAid.LifeCoverNeed_J17);
    }

    // ------------------------------------------------------------------
    // Disbursement total shape (quirk Q6) -- G63 and K5 are mathematically identical
    // ------------------------------------------------------------------

    [Fact]
    public void TotalDisbursementsAndWhatINeedDisbursementsAreAlwaysEqual()
    {
        var input = Blank() with
        {
            CreditorGazetteAdvert = true, CreditorNewspaperAdvert = true,
            LdGazetteAdvert = true, MasterFeeMiddleBand = true, EstateValue = 500000m,
            VehicleCount = 2, LicenceDiskRenewals = true, NatisDuplicate = true,
            RunFirearmReport = true, FirearmStorageMonths = 3,
            PropertyCount = 1, TotalPropertyValue = 800000m, TotalOutstandingBond = 200000m,
            AttorneyDisbursements = true, RatesAndTaxClearances = true, LevyClearances = true,
            BusinessCount = 1, BusinessValuation = true,
            ProvisionalTaxPractitioner = true, BespokeExecutorServices = true, OtherProvisions = true
        };

        var output = EstateCalculatorEngine.Calculate(input, Ruleset);
        Assert.Equal(output.TotalDisbursements_G63, output.WhatINeedDisbursements_K5);
        Assert.True(output.TotalDisbursements_G63 > 0m);
    }

    // ------------------------------------------------------------------
    // EOP extenders and life cover
    // ------------------------------------------------------------------

    [Fact]
    public void EopExtendersSumOnlySelectedTiers()
    {
        var output = EstateCalculatorEngine.Calculate(Blank() with { EopLight = true, EopPremium = true }, Ruleset);
        Assert.Equal(53863m, output.EopLightValue_K7);
        Assert.Equal(0m, output.EopClassicValue_K8);
        Assert.Equal(215452m, output.EopPremiumValue_K9);
        Assert.Equal(53863m + 215452m, output.EopExtendersTotal_K10);
    }

    [Fact]
    public void LifeCoverNeedSumsDebtEstateDutyAndCgtButNotMedicalAid()
    {
        var input = Blank() with
        {
            CellphoneProvision = true, MultichoiceProvision = true, ProvisionalIncomeTax = true,
            TotalOutstandingBond = 100000m, HomeLoans = 50000m, CarFinancing = 30000m,
            ShortTermLoans = 10000m, CreditCard = 5000m, ClothingAccounts = 2000m,
            EstateDuty = 20000m, CapitalGainsTax = 15000m
        };
        var output = EstateCalculatorEngine.Calculate(input, Ruleset);

        var expected = (1000m + 1000m + 5000m) + (100000m + 50000m + 30000m + 10000m + 5000m + 2000m) + (20000m + 15000m);
        Assert.Equal(expected, output.LifeCoverNeed_J17);

        var lifeCoverInput = input with { ExistingLifeCover = expected + 50000m };
        var lifeCoverOutput = EstateCalculatorEngine.Calculate(lifeCoverInput, Ruleset);
        Assert.Equal(50000m, lifeCoverOutput.LifeCoverDifference_J19);
    }

    [Fact]
    public void EstateDutyAndCapitalGainsTaxAreMirroredVerbatimNeverCalculated()
    {
        var output = EstateCalculatorEngine.Calculate(Blank() with { EstateDuty = 123456.78m, CapitalGainsTax = 98765.43m }, Ruleset);
        Assert.Equal(123456.78m, output.EstateDuty_H59);
        Assert.Equal(98765.43m, output.CapitalGainsTax_H60);
    }

    // ------------------------------------------------------------------
    // Executor remuneration (E14/E16 alias, quirk Q5) and blank-input defaults (quirk Q11)
    // ------------------------------------------------------------------

    [Fact]
    public void ExecutorRemunerationIsEstateValueTimesFourPointZeroTwoFivePercent()
    {
        var output = EstateCalculatorEngine.Calculate(Blank() with { EstateValue = 2_000_000m }, Ruleset);
        Assert.Equal(2_000_000m * 0.04025m, output.ExecutorRemuneration_F16);
    }

    [Fact]
    public void FullyBlankInputProducesAllZeroOutputsExceptRulesetMetadata()
    {
        var output = EstateCalculatorEngine.Calculate(Blank(), Ruleset);

        Assert.Equal(0m, output.TotalFees_F63);
        Assert.Equal(0m, output.TotalDisbursements_G63);
        Assert.Equal(0m, output.TotalCashLiability_H63);
        Assert.Equal(0m, output.LifeCoverNeed_J17);
        Assert.Equal("ESTATE_FEE_V1", output.RulesetCode);
        Assert.Equal(1, output.RulesetVersion);
        Assert.Equal(EstateCalculatorRulesetV1Catalog.WorkbookSha256, output.WorkbookSha256);
    }
}
