namespace WillApp.Server.DataAccess.Entities;

public sealed class ChecklistInstanceItem
{
    public int Id { get; init; }
    public int ChecklistInstanceId { get; set; }
    public int TemplateItemId { get; set; }
    public int Status { get; set; }
    public DateTime? StatusDate { get; set; }
    public string? AssignedTo { get; set; }
    public string? ActorAccountId { get; set; }
    public string? Notes { get; set; }
    public string? NotApplicableReason { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int RowVersion { get; set; } = 1;

    public ChecklistInstance ChecklistInstance { get; set; }
    public ChecklistTemplateItem TemplateItem { get; set; }
    public Account AssignedToAccount { get; set; }
    public Account ActorAccount { get; set; }

    public ICollection<ChecklistItemHistory> History { get; set; } = new HashSet<ChecklistItemHistory>();
    public ICollection<ChecklistItemDocument> Documents { get; set; } = new HashSet<ChecklistItemDocument>();
}
