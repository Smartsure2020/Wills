namespace WillApp.Server.DataAccess.Entities;

public sealed class FlowItemDocument
{
    public long DocumentId { get; set; }
    public int FlowItemId { get; set; }

    public Document Document { get; set; }
    public FlowItem FlowItem { get; set; }
}