using WillApp.Server.DataAccess.Enums;

namespace WillApp.Server.Controllers.Flows.Commands.UpdateFlow;

public sealed class UpdateFlowRequest
{
    public int FlowId { get; set; }
    public FlowEnum FlowStage { get; set; }
}