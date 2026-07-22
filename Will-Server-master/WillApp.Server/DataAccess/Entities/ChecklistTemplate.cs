namespace WillApp.Server.DataAccess.Entities;

// Immutable once any ChecklistInstance references it (enforced in application code, not schema:
// see ChecklistTemplateGuard). Later changes require inserting a new Version row under the same Code.
public sealed class ChecklistTemplate
{
    public int Id { get; init; }
    public string Code { get; set; } = string.Empty;
    public int Version { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime EffectiveFrom { get; set; }
    public DateTime? RetiredAt { get; set; }
    public int ApprovalStatus { get; set; }
    public DateTime DateCreated { get; set; }
    public string? CreatedBy { get; set; }

    public ICollection<ChecklistTemplateItem> Items { get; set; } = new HashSet<ChecklistTemplateItem>();
    public ICollection<ChecklistInstance> ChecklistInstances { get; set; } = new HashSet<ChecklistInstance>();
}
