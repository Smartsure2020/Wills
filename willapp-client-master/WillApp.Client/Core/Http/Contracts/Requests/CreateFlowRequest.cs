namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class CreateFlowRequest
{
    public int CustomerId { get; set; }
    public int FlowTypeId { get; set; }
    public string AssignedTo { get; set; } = string.Empty;
}
