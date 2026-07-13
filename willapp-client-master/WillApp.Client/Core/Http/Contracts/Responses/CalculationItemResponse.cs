namespace WillApp.Client.Core.Http.Contracts.Responses;

public sealed class CalculationItemResponse
{
    public List<CalculationItem> PropertyItems { get; set; } = [];
    public List<CalculationItem> VehicleItems { get; set; } = [];
    public List<CalculationItem> CreditItems { get; set; } = [];
    public List<CalculationItem> InvestmentItems { get; set; } = [];
}