namespace WillApp.Server.DataAccess.Entities;

// Deliberately holds no persisted progress-summary column: progress is always computed from
// ChecklistInstanceItem rows at read time (single source of truth, avoids drift). See
// RECOVERY_GATE5B2B/04_STATUS_AND_HISTORY.md for the reasoning.
public sealed class ChecklistInstance
{
    public int Id { get; init; }
    public int EstateMatterId { get; set; }
    public int TemplateId { get; set; }
    public DateTime DateCreated { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    public EstateMatter EstateMatter { get; set; }
    public ChecklistTemplate Template { get; set; }
    public ICollection<ChecklistInstanceItem> Items { get; set; } = new HashSet<ChecklistInstanceItem>();
}
