namespace WillApp.Server.DataAccess.Entities;

public class FlowItem
{
    public int Id { get; set; }
    public int FlowControlId { get; set; }
    public int FlowControlItemId { get; set; }
    public DateTime? CheckedDate { get; set; }
    public string? CheckedBy { get; set; }
    public bool Applicable { get; set; }
    public int OrderBy { get; set; }

    public Account Checker { get; set; }
    public FlowControl FlowControl { get; set; }
    public FlowControlItem FlowControlItem { get; set; }


    public ICollection<FlowItemDocument> FlowItemDocuments { get; set; } = new HashSet<FlowItemDocument>();
}