namespace WillApp.Server.Controllers.Flows.Commands.UpdateFlowStage;

public sealed class UpdateFlowRequest
{
    public int Id { get; set; }
    public int FlowControlId { get; set; }
    public bool Applicable { get; set; }
}