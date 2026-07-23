namespace WillApp.Server.DataAccess.Entities;

// One flat tariff/rate/threshold constant, traceable to a single workbook cell or formula literal
// via SourceCell (see EstateCalculatorRulesetV1Catalog for the full annotated list).
public sealed class EstateCalculatorRulesetTariff
{
    public int Id { get; init; }
    public int RulesetId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string SourceCell { get; set; } = string.Empty;
    public decimal Amount { get; set; }

    public EstateCalculatorRuleset Ruleset { get; set; }
}
