using Newtonsoft.Json;
using Ojave.Core.System;

namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class BrokerRequest : PagedBase
{
    public int AccountTypeId  { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string SearchText { get; set; }
}