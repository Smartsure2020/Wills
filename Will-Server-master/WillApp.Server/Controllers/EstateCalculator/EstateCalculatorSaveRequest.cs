using WillApp.Server.Calculator;

namespace WillApp.Server.Controllers.EstateCalculator;

public sealed class EstateCalculatorSaveRequest
{
    public EstateCalculatorInput Input { get; set; }
    public int? CustomerId { get; set; }
    public int? EstateMatterId { get; set; }
    public string? Label { get; set; }
}
