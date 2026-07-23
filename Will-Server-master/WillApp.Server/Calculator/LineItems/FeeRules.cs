using WillApp.Server.Calculator.Excel;

namespace WillApp.Server.Calculator.LineItems;

// Fees column (Calculator!F). RECOVERY_GATE5B2C_HANDOFF/03 § Fees column.
public static class FeeRules
{
    // Calculator!F16 (manifest #3 VISIBLE_OUTPUT) = E16*4.025%, where E16 = E14 (alias, quirk Q5).
    public static decimal ExecutorRemuneration(EstateCalculatorInput input, EstateCalculatorRulesetSnapshot ruleset)
        => Math.Round(input.EstateValue * ruleset.Tariff(EstateCalculatorTariffCode.ExecutorRemunerationPercent), 2, MidpointRounding.AwayFromZero);

    // Calculator!F30 (manifest #4 VISIBLE_OUTPUT):
    // =IF(AND(E30="Yes", E28>0),
    //      IF(E28 < Data!F83, Data!G82,
    //         VLOOKUP(E28,Conveyance,3,TRUE) * ROUNDUP((E28 - VLOOKUP(E28,Conveyance,1,TRUE)) / VLOOKUP(E28,Conveyance,4,TRUE), 0)
    //           + VLOOKUP(E28,Conveyance,2,TRUE)),
    //      0)
    // Note the workbook uses the literal "Yes" here rather than ChoiceName like every other gate
    // (quirk Q16) -- behaviourally identical since ChoiceName == "Yes", preserved verbatim.
    // Data!F82:F86 lower bounds: [0, 100000, 500000, 1000000, 5000000]. Below F83 (100000) the
    // conveyancing fee is the flat Data!G82 base fee; above it, an approximate-match VLOOKUP picks
    // the band and scales by the number of increments above that band's lower bound (quirk Q10).
    public static decimal Conveyancing(EstateCalculatorInput input, EstateCalculatorRulesetSnapshot ruleset)
    {
        if (!input.Conveyancing || input.TotalPropertyValue <= 0m) return 0m;

        var bands = ruleset.ConveyanceBands;
        var lowBand = bands[0];
        var secondBand = bands[1];

        if (input.TotalPropertyValue < secondBand.LowerBound)
        {
            return lowBand.BaseFee;
        }

        var band = ExcelMath.FindConveyanceBand(input.TotalPropertyValue, bands);
        var incrementValue = band.IncrementValue ?? 1m;
        var increments = ExcelMath.RoundUp((input.TotalPropertyValue - band.LowerBound) / incrementValue, 0);
        return (band.IncrementFee ?? 0m) * increments + band.BaseFee;
    }

    // Calculator!F50 (manifest #5 VISIBLE_OUTPUT) = IF(E50=ChoiceName, Data!I53, 0).
    // Data!I53 = PV(I50, I52, -I51, 0, 0), the ONLY trust formula reached by any visible output
    // (RECOVERY_GATE5B2C_HANDOFF/03 § A -- the seven critical parity decisions). Data!D52 and all
    // of Sheet1 are decoy alternatives, deliberately not implemented (quirk Q2).
    //   Data!I50 = -0.021143604168843876   (ruleset.TrustDiscountRate -- genuinely negative, quirk Q3)
    //   Data!I51 = E51*D51/100 = TrustCapital * TrustAdminFeePercent / 100
    //   Data!I52 = F51 = TrustTermYears
    public static decimal TrustAdminFees(EstateCalculatorInput input, EstateCalculatorRulesetSnapshot ruleset)
    {
        if (!input.TrustSelected) return 0m;

        var annualPayment = input.TrustCapital * ruleset.TrustAdminFeePercent / 100m;
        return ExcelPv.Pv(ruleset.TrustDiscountRate, input.TrustTermYears, -annualPayment, 0m, 0);
    }

    // Calculator!F63 (manifest #6 VISIBLE_OUTPUT) = F16+F30+F50.
    public static decimal TotalFees(decimal executorRemuneration, decimal conveyancing, decimal trustAdminFees)
        => executorRemuneration + conveyancing + trustAdminFees;
}
