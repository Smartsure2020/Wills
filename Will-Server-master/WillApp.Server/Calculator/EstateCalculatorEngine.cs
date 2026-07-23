using WillApp.Server.Calculator.LineItems;

namespace WillApp.Server.Calculator;

// Pure, stateless, server-side-authoritative entry point for Gate 5B2C (Estate Fees Calculator
// Exact Workbook Parity). Calculate() has no side effects and touches no database -- callers
// (EstateCalculatorController, tests, the Excel-COM parity harness) supply the input and a
// ruleset snapshot and get a fully-populated output back. See
// RECOVERY_GATE5B2C_HANDOFF/03_VISIBLE_CALCULATION_PATH.md for the full dependency graph this
// method reproduces.
public static class EstateCalculatorEngine
{
    public static EstateCalculatorOutput Calculate(EstateCalculatorInput input, EstateCalculatorRulesetSnapshot ruleset)
    {
        // Fees column
        var executorRemuneration = FeeRules.ExecutorRemuneration(input, ruleset);
        var conveyancing = FeeRules.Conveyancing(input, ruleset);
        var trustAdminFees = FeeRules.TrustAdminFees(input, ruleset);
        var totalFees = FeeRules.TotalFees(executorRemuneration, conveyancing, trustAdminFees);

        // Disbursements column
        var g6 = DisbursementRules.CreditorGazetteAdvert(input, ruleset);
        var g7 = DisbursementRules.CreditorNewspaperAdvert(input, ruleset);
        var g9 = DisbursementRules.LdGazetteAdvert(input, ruleset);
        var g10 = DisbursementRules.LdNewspaperAdvert(input, ruleset);
        var g13 = DisbursementRules.MasterFeeMiddleBand(input, ruleset);
        var g14 = DisbursementRules.MasterFeeHighBand(input, ruleset);
        var g19 = DisbursementRules.LicenceDiskRenewals(input, ruleset);
        var g20 = DisbursementRules.NatisDuplicate(input, ruleset);
        var g21 = DisbursementRules.VehicleValuations(input, ruleset);
        var g24 = DisbursementRules.FirearmReport(input, ruleset);
        var g25 = DisbursementRules.FirearmStorage(input, ruleset);
        var g31 = DisbursementRules.AttorneyDisbursements(input, ruleset);
        var g32 = DisbursementRules.RatesAndTaxClearances(input, ruleset);
        var g33 = DisbursementRules.LevyClearances(input, ruleset);
        var g34 = DisbursementRules.PropertyValuation(input, ruleset);
        var g35 = DisbursementRules.BondCancellationFees(input, ruleset);
        var g38 = DisbursementRules.BusinessValuation(input, ruleset);
        var g40 = DisbursementRules.ProvisionalTaxPractitioner(input, ruleset);
        var g45 = DisbursementRules.BespokeExecutorServices(input, ruleset);
        var g46 = DisbursementRules.OtherProvisions(input, ruleset);
        var totalDisbursements = DisbursementRules.TotalDisbursements(
            g6, g7, g9, g10, g13, g14, g19, g20, g21, g24, g25, g31, g32, g33, g34, g35, g38, g40, g45, g46);

        // Cash liability column
        var h41 = CashLiabilityRules.CellphoneProvision(input, ruleset);
        var h42 = CashLiabilityRules.MultichoiceProvision(input, ruleset);
        var h43 = CashLiabilityRules.ProvisionalIncomeTax(input, ruleset);
        var h44 = CashLiabilityRules.MedicalAidProvision(input, ruleset);
        var h52 = CashLiabilityRules.OutstandingBond(input);
        var h53 = CashLiabilityRules.HomeLoans(input);
        var h54 = CashLiabilityRules.CarFinancing(input);
        var h55 = CashLiabilityRules.ShortTermLoans(input);
        var h56 = CashLiabilityRules.CreditCard(input);
        var h57 = CashLiabilityRules.ClothingAccounts(input);
        var h59 = CashLiabilityRules.EstateDuty(input);
        var h60 = CashLiabilityRules.CapitalGainsTax(input);
        var totalCashLiability = CashLiabilityRules.TotalCashLiability(h41, h42, h43, h52, h53, h54, h55, h56, h57, h59, h60);

        // Plan / EOP comparison
        var planMib = PlanRules.PlanMib(input.Plan, totalFees, ruleset);
        var planEop = PlanRules.PlanEop(input.Plan, ruleset);
        var planGap = PlanRules.PlanGap(input.Plan, ruleset);
        var whatINeedFees = PlanRules.WhatINeedFees(executorRemuneration, conveyancing, trustAdminFees);
        var whatINeedDisbursements = PlanRules.WhatINeedDisbursements(
            g6, g7, g9, g10, g13, g14, g19, g20, g21, g24, g25, g31, g32, g33, g34, g35, g38, g40, g45, g46);
        var mibDifference = PlanRules.MibDifference(planMib, whatINeedFees);
        var eopDifference = PlanRules.EopDifference(planEop, whatINeedDisbursements);
        var k7 = PlanRules.EopLightValue(input, ruleset);
        var k8 = PlanRules.EopClassicValue(input, ruleset);
        var k9 = PlanRules.EopPremiumValue(input, ruleset);
        var eopExtendersTotal = PlanRules.EopExtendersTotal(k7, k8, k9);
        var whatINeedEop = PlanRules.WhatINeedEop(whatINeedDisbursements);
        var totalEopCapacity = PlanRules.TotalEopCapacity(eopExtendersTotal, planEop);
        var eopSurplusShortfall = PlanRules.EopSurplusShortfall(totalEopCapacity, whatINeedEop);

        // Life cover
        var lifeCoverNeed = LifeCoverRules.LifeCoverNeed(h41, h42, h43, h52, h53, h54, h55, h56, h57, h59, h60);
        var lifeCoverDifference = LifeCoverRules.LifeCoverDifference(input.ExistingLifeCover, lifeCoverNeed);

        return new EstateCalculatorOutput(
            ExecutorRemuneration_F16: executorRemuneration,
            Conveyancing_F30: conveyancing,
            TrustAdminFees_F50: trustAdminFees,
            TotalFees_F63: totalFees,

            CreditorGazetteAdvert_G6: g6,
            CreditorNewspaperAdvert_G7: g7,
            LdGazetteAdvert_G9: g9,
            LdNewspaperAdvert_G10: g10,
            MasterFeeMiddleBand_G13: g13,
            MasterFeeHighBand_G14: g14,
            LicenceDiskRenewals_G19: g19,
            NatisDuplicate_G20: g20,
            VehicleValuations_G21: g21,
            FirearmReport_G24: g24,
            FirearmStorage_G25: g25,
            AttorneyDisbursements_G31: g31,
            RatesAndTaxClearances_G32: g32,
            LevyClearances_G33: g33,
            PropertyValuation_G34: g34,
            BondCancellationFees_G35: g35,
            BusinessValuation_G38: g38,
            ProvisionalTaxPractitioner_G40: g40,
            BespokeExecutorServices_G45: g45,
            OtherProvisions_G46: g46,
            TotalDisbursements_G63: totalDisbursements,

            CellphoneProvision_H41: h41,
            MultichoiceProvision_H42: h42,
            ProvisionalIncomeTax_H43: h43,
            MedicalAidProvision_H44: h44,
            OutstandingBond_H52: h52,
            HomeLoans_H53: h53,
            CarFinancing_H54: h54,
            ShortTermLoans_H55: h55,
            CreditCard_H56: h56,
            ClothingAccounts_H57: h57,
            EstateDuty_H59: h59,
            CapitalGainsTax_H60: h60,
            TotalCashLiability_H63: totalCashLiability,

            PlanMib_J4: planMib,
            PlanEop_K4: planEop,
            PlanGap_L4: planGap,
            WhatINeedFees_J5: whatINeedFees,
            WhatINeedDisbursements_K5: whatINeedDisbursements,
            MibDifference_J6: mibDifference,
            EopDifference_K6: eopDifference,
            EopLightValue_K7: k7,
            EopClassicValue_K8: k8,
            EopPremiumValue_K9: k9,
            EopExtendersTotal_K10: eopExtendersTotal,
            WhatINeedEop_K11: whatINeedEop,
            TotalEopCapacity_K12: totalEopCapacity,
            EopSurplusShortfall_K13: eopSurplusShortfall,

            LifeCoverNeed_J17: lifeCoverNeed,
            LifeCoverDifference_J19: lifeCoverDifference,

            RulesetCode: ruleset.Code,
            RulesetVersion: ruleset.Version,
            WorkbookSha256: ruleset.WorkbookSha256
        );
    }
}
