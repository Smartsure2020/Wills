namespace WillApp.Server.DataAccess.Entities;

public sealed class FlowType
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;

    public ICollection<Flow> Flows { get; set; } = new HashSet<Flow>();
    public ICollection<FlowControl> FlowControls { get; set; } = new HashSet<FlowControl>();
    public ICollection<FlowControlItem> FlowControlItems { get; set; } = new HashSet<FlowControlItem>();
}