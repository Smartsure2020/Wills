namespace WillApp.Server.DataAccess.Dtos.Requests;

public readonly struct CreateFlowRequestDto
{
    public CreateFlowRequestDto(int customerId, int flowTypeId)
    {
        CustomerId = customerId;
        FlowTypeId = flowTypeId;
    }

    public int CustomerId { get; private init; }
    public int FlowTypeId { get; private init; }
}