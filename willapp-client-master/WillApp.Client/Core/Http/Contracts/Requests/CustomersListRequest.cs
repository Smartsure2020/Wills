using Newtonsoft.Json;
using Ojave.Core.System;

namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class CustomersListRequest : PagedBase
{
    //public int CountryId { get; set; }
    //public int MaritalStatusId { get; set; }
    //public int WishesId { get; set; }
    //public decimal IncomeMin { get; set; }
    //public decimal IncomeMax { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string SearchText { get; set; }

    //[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    //public bool? IsSmoker { get; set; }
}
