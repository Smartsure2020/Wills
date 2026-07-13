using Newtonsoft.Json;
using Ojave.Core.System;
using WillApp.Client.Core.Enums;

namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class OpenFlowRequest : PagedBase
{
    public int FlowTypeId { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string SearchText { get; set; }

    public FlowEnum Stage { get; set; } = FlowEnum.None;
}
