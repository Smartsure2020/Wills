namespace WillApp.Server.DataAccess.Entities;

// One plan's MIB/ILB/EOP/GAP row (Data!C5:G12). Mib is null for Feeplan Classic -- its MIB is a
// live formula (Data!D6 = Calculator!J5*90%), computed at runtime, not stored (quirk Q17). Ilb is
// stored for ruleset completeness but never surfaced in the response DTO (quirk Q13).
public sealed class EstateCalculatorRulesetPlan
{
    public int Id { get; init; }
    public int RulesetId { get; set; }
    public int PlanCode { get; set; }
    public decimal? Mib { get; set; }
    public decimal Ilb { get; set; }
    public decimal Eop { get; set; }
    public decimal Gap { get; set; }
    public string SourceRow { get; set; } = string.Empty;

    public EstateCalculatorRuleset Ruleset { get; set; }
}
