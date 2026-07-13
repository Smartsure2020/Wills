using Newtonsoft.Json;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class DocumentAddRequest
{
    public long ParentId { get; set; }
    public int CustomerId { get; set; }
    public int FlowItemId { get; set; }
    public bool IsFolder { get; set; }
    public bool InVault { get; set; }
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string DocumentName { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string Password { get; set; }
    public CommonFileItem FileInfo { get; set; } = new();
}
