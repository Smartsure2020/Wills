namespace WillApp.Server.Calculator.LineItems;

// Plan / EOP comparison rows (Calculator!J4:L4, J5:K13). RECOVERY_GATE5B2C_HANDOFF/03 § Plan/needs
// column and § F (Feeplan Classic).
public static class PlanRules
{
    // Calculator!J4/K4/L4 (manifest #41/#46/#56 VISIBLE_OUTPUT) =
    //   VLOOKUP($C$4, Data!$C$5:$G$12, C6|C7|C8, FALSE), where C6=2 (MIB/D column), C7=4
    //   (EOP/F column), C8=5 (GAP/G column). Column index 3 (ILB/E column) is deliberately never
    //   read (quirk Q13).
    // Feeplan Classic's MIB is Data!D6 = Calculator!J5*90%, a live formula, not a stored plan
    // value (quirk Q17) -- computed here from the already-calculated fee total instead.
    public static decimal PlanMib(PlanCode plan, decimal totalFees_J5, EstateCalculatorRulesetSnapshot ruleset)
    {
        if (plan == PlanCode.FeeplanClassic)
        {
            return Math.Round(totalFees_J5 * ruleset.Tariff(EstateCalculatorTariffCode.FeeplanClassicMibPercent), 2, MidpointRounding.AwayFromZero);
        }
        return ruleset.Plans[plan].Mib ?? 0m;
    }

    public static decimal PlanEop(PlanCode plan, EstateCalculatorRulesetSnapshot ruleset) => ruleset.Plans[plan].Eop;
    public static decimal PlanGap(PlanCode plan, EstateCalculatorRulesetSnapshot ruleset) => ruleset.Plans[plan].Gap;

    // Calculator!J5 (manifest #42 VISIBLE_OUTPUT) = F16+F30+F50 (== F63, "What I Need" fees row).
    public static decimal WhatINeedFees(decimal executorRemuneration, decimal conveyancing, decimal trustAdminFees)
        => executorRemuneration + conveyancing + trustAdminFees;

    // Calculator!K5 (manifest #47 VISIBLE_OUTPUT) =
    //   SUM(G6:G7)+SUM(G9:G10)+SUM(G13:G14)+SUM(G19:G21)+SUM(G24:G25)+SUM(G31:G35)+SUM(G40:G46)+G38
    // Mathematically identical to G63 but a differently-shaped SUM (quirk Q6) -- SUM(G40:G46)
    // only picks up G40/G45/G46 since G41..G44 are blank in the G column (their formulas live in
    // H instead). Preserved as a separate visible cell, not unified with G63.
    public static decimal WhatINeedDisbursements(
        decimal g6, decimal g7, decimal g9, decimal g10,
        decimal g13, decimal g14,
        decimal g19, decimal g20, decimal g21,
        decimal g24, decimal g25,
        decimal g31, decimal g32, decimal g33, decimal g34, decimal g35,
        decimal g38, decimal g40, decimal g45, decimal g46)
        => (g6 + g7) + (g9 + g10) + (g13 + g14) + (g19 + g20 + g21) + (g24 + g25)
           + (g31 + g32 + g33 + g34 + g35) + (g40 + g45 + g46) + g38;

    // Calculator!J6 = J4-J5, Calculator!K6 = K4-K5
    public static decimal MibDifference(decimal planMib, decimal whatINeedFees) => planMib - whatINeedFees;
    public static decimal EopDifference(decimal planEop, decimal whatINeedDisbursements) => planEop - whatINeedDisbursements;

    // Calculator!K7 = IF(J7=ChoiceName, Data!D53, 0)
    public static decimal EopLightValue(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.EopLight ? r.Tariff(EstateCalculatorTariffCode.EopLight) : 0m;

    // Calculator!K8 = IF(J8=ChoiceName, Data!D54, 0). MUST read Data!D54 (107724), never the
    // adjacent Data!E54 (107726) -- RECOVERY_GATE5B2C_HANDOFF/03 § C, one of the seven critical
    // parity decisions. The ruleset seed stores only D54's value under EopClassic.
    public static decimal EopClassicValue(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.EopClassic ? r.Tariff(EstateCalculatorTariffCode.EopClassic) : 0m;

    // Calculator!K9 = IF(J9=ChoiceName, Data!D55, 0)
    public static decimal EopPremiumValue(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.EopPremium ? r.Tariff(EstateCalculatorTariffCode.EopPremium) : 0m;

    // Calculator!K10 = SUM(K7:K9)
    public static decimal EopExtendersTotal(decimal k7, decimal k8, decimal k9) => k7 + k8 + k9;

    // Calculator!K11 = K5
    public static decimal WhatINeedEop(decimal whatINeedDisbursements) => whatINeedDisbursements;

    // Calculator!K12 = K10+K4
    public static decimal TotalEopCapacity(decimal eopExtendersTotal, decimal planEop) => eopExtendersTotal + planEop;

    // Calculator!K13 = K12-K11
    public static decimal EopSurplusShortfall(decimal totalEopCapacity, decimal whatINeedEop) => totalEopCapacity - whatINeedEop;
}
