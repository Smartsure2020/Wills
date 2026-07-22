namespace WillApp.Server.DataAccess.Entities;

public sealed class ChecklistTemplateItem
{
    public int Id { get; init; }
    public int TemplateId { get; set; }
    public int SequenceNumber { get; set; }
    public string ActionVerb { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Note { get; set; }
    public int LegalReviewStatus { get; set; }
    public string? RuleMetadataJson { get; set; }
    public bool Active { get; set; } = true;

    public ChecklistTemplate Template { get; set; }
    public ICollection<ChecklistInstanceItem> InstanceItems { get; set; } = new HashSet<ChecklistInstanceItem>();
}
