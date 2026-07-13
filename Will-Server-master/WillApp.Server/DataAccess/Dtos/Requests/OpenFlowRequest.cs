using WillApp.Server.DataAccess.Enums;

namespace WillApp.Server.DataAccess.Dtos.Requests;

public sealed class OpenFlowRequest : PagedBase
{
    public int FlowTypeId { get; set; }
    public string SearchText { get; set; } = string.Empty;
    public FlowEnum Stage { get; set; } = FlowEnum.None;
}