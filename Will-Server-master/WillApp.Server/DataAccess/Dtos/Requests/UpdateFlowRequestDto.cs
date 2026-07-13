using WillApp.Server.DataAccess.Enums;

namespace WillApp.Server.DataAccess.Dtos.Requests;

public readonly struct UpdateFlowRequestDto
{
    public UpdateFlowRequestDto(int flowId, FlowEnum flowStage)
    {
        FlowId = flowId;
        FlowStage = flowStage;
    }

    public int FlowId { get; private init; }
    public FlowEnum FlowStage { get; private init; }
}