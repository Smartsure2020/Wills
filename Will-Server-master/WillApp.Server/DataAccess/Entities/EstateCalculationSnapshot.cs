namespace WillApp.Server.DataAccess.Entities;

// Insert-only. No update/delete path is exposed anywhere in the application (mirrors
// CustomerIntakeHistory's audit-trail convention). Records one server-computed estate-fee
// calculation, linked to a Customer and/or an Estate Matter, with the actor always coming from
// ICurrentUserService -- never client-supplied. InputJson/OutputJson are the normalized
// EstateCalculatorInput/EstateCalculatorOutput payloads at the time of calculation; WorkbookSha256
// is copied from the ruleset row so a snapshot remains self-describing even if a later ruleset
// version is seeded.
public sealed class EstateCalculationSnapshot
{
    public long Id { get; init; }
    public int RulesetId { get; set; }
    public int? CustomerId { get; set; }
    public int? EstateMatterId { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string? Label { get; set; }
    public string InputJson { get; set; } = string.Empty;
    public string OutputJson { get; set; } = string.Empty;
    public string WorkbookSha256 { get; set; } = string.Empty;

    public EstateCalculatorRuleset Ruleset { get; set; }
    public Customer? Customer { get; set; }
    public EstateMatter? EstateMatter { get; set; }
    public Account CreatedByAccount { get; set; }
}
