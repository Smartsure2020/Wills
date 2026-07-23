namespace WillApp.Server.DataAccess.Entities;

// One row of the conveyancing scale (Data!F82:I86, named range "Conveyance"). IncrementFee and
// IncrementValue are null for band 0 -- the workbook's F30 formula never reaches the
// VLOOKUP-based increment calculation for that band (quirk Q10).
public sealed class EstateCalculatorRulesetConveyanceBand
{
    public int Id { get; init; }
    public int RulesetId { get; set; }
    public int BandIndex { get; set; }
    public decimal LowerBound { get; set; }
    public decimal BaseFee { get; set; }
    public decimal? IncrementFee { get; set; }
    public decimal? IncrementValue { get; set; }

    public EstateCalculatorRuleset Ruleset { get; set; }
}
