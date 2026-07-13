namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class GetCustomerRequest
{
    public int CustomerId { get; init; }
    public int FlowTypeId { get; init; }
}