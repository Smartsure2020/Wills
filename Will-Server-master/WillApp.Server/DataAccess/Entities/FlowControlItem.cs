namespace WillApp.Server.DataAccess.Entities;

public sealed class FlowControlItem
{
    public int Id { get; set; }
    public int FlowTypeId { get; set; }
    public string Abbreviation { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int OrderBy { get; set; }

    public FlowType FlowType { get; set; }

    public ICollection<FlowItem> FlowItems { get; set; } = new HashSet<FlowItem>();
}