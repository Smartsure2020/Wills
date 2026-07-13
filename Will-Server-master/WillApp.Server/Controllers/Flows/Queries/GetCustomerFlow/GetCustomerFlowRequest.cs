namespace WillApp.Server.Controllers.Flows.Queries.GetCustomerFlow;

public sealed class GetCustomerFlowRequest
{
    public int CustomerId { get; init; }
    public int FlowTypeId { get; init; }
}