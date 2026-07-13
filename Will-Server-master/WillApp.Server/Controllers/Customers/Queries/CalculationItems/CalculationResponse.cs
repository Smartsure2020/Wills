using WillApp.Server.DataAccess.Dtos;

namespace WillApp.Server.Controllers.Customers.Queries.CalculationItems;

public sealed class CalculationResponse
{
    public List<CalculationItemDto> PropertyItems { get; set; } = [];
    public List<CalculationItemDto> VehicleItems { get; set; } = [];
    public List<CalculationItemDto> CreditItems { get; set; } = [];
    public List<CalculationItemDto> InvestmentItems { get; set; } = [];
}