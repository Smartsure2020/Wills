namespace WillApp.Server.Controllers.Flows.Commands.CreateFlowControl;

public sealed class CreateControlFlowRequest
{
    public string AssignedTo { get; init; } = string.Empty;
    public int CustomerId { get; init; }
    public int FlowTypeId { get; init; }
}