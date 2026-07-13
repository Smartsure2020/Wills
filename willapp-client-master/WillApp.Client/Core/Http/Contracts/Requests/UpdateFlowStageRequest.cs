using WillApp.Client.Core.Enums;

namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class UpdateFlowStageRequest
{
    public int Id { get; set; }
    public int FlowControlId { get; set; }
    public bool Applicable { get; set; }
}
