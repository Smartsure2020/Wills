using System.Text.Json.Serialization;

namespace WillApp.Client.Core.Http.Contracts.Responses;

public sealed class CalculationItem
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int CalculationItemTypeId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal? Value { get; set; }
}