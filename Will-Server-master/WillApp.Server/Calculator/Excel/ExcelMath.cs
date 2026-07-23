namespace WillApp.Server.Calculator.Excel;

// Decimal-safe reproductions of the Excel functions the visible calculation path uses
// (RECOVERY_GATE5B2C_HANDOFF/06 § Excel-compat function boundaries). IF/AND/SUM/MIN/MAX map
// directly onto C# operators and LINQ, so only ROUNDUP and the approximate-match VLOOKUP used
// by the conveyancing formula (Calculator!F30) need dedicated helpers.
public static class ExcelMath
{
    // Excel ROUNDUP(value, 0): away-from-zero ceiling, not banker's rounding. Used inside the
    // conveyancing formula to count how many increments above a band's lower bound the property
    // value falls (RECOVERY_GATE5B2C_HANDOFF/03 § F30).
    public static decimal RoundUp(decimal value, int digits = 0)
    {
        decimal factor = 1m;
        for (var i = 0; i < digits; i++) factor *= 10m;

        var scaled = value * factor;
        var rounded = value >= 0 ? Math.Ceiling(scaled) : Math.Floor(scaled);
        return rounded / factor;
    }

    // Approximate-match VLOOKUP(key, table, ..., TRUE) semantics: the table (Data!F82:I86, named
    // range "Conveyance") is sorted ascending by lower bound, and Excel returns the row with the
    // largest lower bound that is <= key. Bands is expected sorted ascending by LowerBound.
    public static ConveyanceBand FindConveyanceBand(decimal propertyValue, IReadOnlyList<ConveyanceBand> bands)
    {
        var match = bands[0];
        foreach (var band in bands)
        {
            if (band.LowerBound <= propertyValue) match = band;
            else break;
        }
        return match;
    }
}
