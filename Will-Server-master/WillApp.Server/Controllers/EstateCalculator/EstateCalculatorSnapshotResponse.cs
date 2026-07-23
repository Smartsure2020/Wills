using WillApp.Server.Calculator;

namespace WillApp.Server.Controllers.EstateCalculator;

public sealed class EstateCalculatorSnapshotResponse
{
    public long Id { get; set; }
    public int RulesetId { get; set; }
    public string RulesetCode { get; set; } = string.Empty;
    public int RulesetVersion { get; set; }
    public int? CustomerId { get; set; }
    public int? EstateMatterId { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string? Label { get; set; }
    public EstateCalculatorInput Input { get; set; }
    public EstateCalculatorOutput Output { get; set; }
}

public sealed class EstateCalculatorSnapshotListItem
{
    public long Id { get; set; }
    public int? CustomerId { get; set; }
    public int? EstateMatterId { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string? Label { get; set; }
    public decimal TotalFees { get; set; }
    public decimal TotalDisbursements { get; set; }
    public decimal LifeCoverNeed { get; set; }
}
