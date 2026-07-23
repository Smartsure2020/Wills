namespace WillApp.Server.Calculator.LineItems;

// Cash Liability column (Calculator!H). RECOVERY_GATE5B2C_HANDOFF/03 § Cash Liability column.
public static class CashLiabilityRules
{
    // Calculator!H41 = IF(E41=ChoiceName, Data!D45, 0)
    public static decimal CellphoneProvision(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.CellphoneProvision ? r.Tariff(EstateCalculatorTariffCode.CellphoneProvision) : 0m;

    // Calculator!H42 = IF(E42=ChoiceName, Data!D46, 0)
    public static decimal MultichoiceProvision(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.MultichoiceProvision ? r.Tariff(EstateCalculatorTariffCode.MultichoiceProvision) : 0m;

    // Calculator!H43 = IF(E43=ChoiceName, Data!D48, 0)
    public static decimal ProvisionalIncomeTax(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.ProvisionalIncomeTax ? r.Tariff(EstateCalculatorTariffCode.ProvisionalIncomeTax) : 0m;

    // Calculator!H44 = IF(E44=ChoiceName, Data!D47, 0). CALCULATED but deliberately excluded from
    // H63 and J17 (RECOVERY_GATE5B2C_HANDOFF/05 quirk Q1 / § D of 03). Row is still shown to the
    // user -- do not fold it into either total.
    public static decimal MedicalAidProvision(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.MedicalAidProvision ? r.Tariff(EstateCalculatorTariffCode.MedicalAidProvision) : 0m;

    // Calculator!E52 = E29 (bond mirror); Calculator!H52 = E52 (quirk Q7 -- appears 3x in the
    // workbook: E29 input, E52/H52 debt mirror, and as a driver of G35 bond cancellation fees).
    public static decimal OutstandingBond(EstateCalculatorInput i) => i.TotalOutstandingBond;

    // Calculator!H53..H57 = E53..E57 (plain mirrors)
    public static decimal HomeLoans(EstateCalculatorInput i) => i.HomeLoans;
    public static decimal CarFinancing(EstateCalculatorInput i) => i.CarFinancing;
    public static decimal ShortTermLoans(EstateCalculatorInput i) => i.ShortTermLoans;
    public static decimal CreditCard(EstateCalculatorInput i) => i.CreditCard;
    public static decimal ClothingAccounts(EstateCalculatorInput i) => i.ClothingAccounts;

    // Calculator!H59 = E59, Calculator!H60 = E60 -- manual inputs, never calculated (Task boundary
    // #8 / RECOVERY_GATE5B2C_HANDOFF/03 § G).
    public static decimal EstateDuty(EstateCalculatorInput i) => i.EstateDuty;
    public static decimal CapitalGainsTax(EstateCalculatorInput i) => i.CapitalGainsTax;

    // Calculator!H63 (manifest #40 VISIBLE_OUTPUT) = SUM(H41:H43)+SUM(H52:H57)+SUM(H59:H60).
    // H44 (medical aid) is skipped by the SUM range jump from H43 to H52 -- preserve exactly.
    public static decimal TotalCashLiability(
        decimal h41, decimal h42, decimal h43,
        decimal h52, decimal h53, decimal h54, decimal h55, decimal h56, decimal h57,
        decimal h59, decimal h60)
        => (h41 + h42 + h43) + (h52 + h53 + h54 + h55 + h56 + h57) + (h59 + h60);
}
