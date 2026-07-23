namespace WillApp.Server.DataAccess.Entities;

// Versioned header row for one workbook-parity ruleset (Gate 5B2C). Immutable once seeded --
// see EstateCalculatorRulesetGuard. A future workbook correction inserts a new (Code, Version)
// row; this row's Tariffs/Plans/ConveyanceBands are never edited in place.
public sealed class EstateCalculatorRuleset
{
    public int Id { get; init; }
    public string Code { get; set; } = string.Empty;
    public int Version { get; set; }
    public string Title { get; set; } = string.Empty;
    public string WorkbookFilename { get; set; } = string.Empty;
    public string WorkbookSha256 { get; set; } = string.Empty;
    // Data!D51 and Data!I50. Stored on the header row (not as a "tariff" row) because they are
    // scalar trust-PV inputs consumed by exactly one formula (Data!I53), not a per-item tariff.
    public decimal TrustAdminFeePercent { get; set; }
    public decimal TrustDiscountRate { get; set; }
    public int ApprovalStatus { get; set; }
    // Management did not supply an effective date for the workbook -- do not invent one from the
    // seed timestamp (mirrors the ChecklistTemplate convention from Gate 5B2B).
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? RetiredAt { get; set; }
    public DateTime DateCreated { get; set; }

    public ICollection<EstateCalculatorRulesetTariff> Tariffs { get; set; } = new HashSet<EstateCalculatorRulesetTariff>();
    public ICollection<EstateCalculatorRulesetPlan> Plans { get; set; } = new HashSet<EstateCalculatorRulesetPlan>();
    public ICollection<EstateCalculatorRulesetConveyanceBand> ConveyanceBands { get; set; } = new HashSet<EstateCalculatorRulesetConveyanceBand>();
    public ICollection<EstateCalculationSnapshot> Snapshots { get; set; } = new HashSet<EstateCalculationSnapshot>();
}
