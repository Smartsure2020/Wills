using System.Collections;

namespace WillApp.Server.DataAccess.Entities;

public sealed class FlowControl
{
    public int Id { get; set; }
    public int FlowTypeId { get; set; }
    public int CustomerId { get; set; }
    public bool Completed { get; set; }
    public DateTime DateCreated { get; set; }
    public string AssignedTo { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;

    public Account AssignedByAccount { get; set; }
    public Account CreatedByAccount { get; set; }
    public Customer Customer { get; set; }
    public FlowType FlowType { get; set; }

    public ICollection<FlowItem> FlowItems { get; set; } = new HashSet<FlowItem>();
}