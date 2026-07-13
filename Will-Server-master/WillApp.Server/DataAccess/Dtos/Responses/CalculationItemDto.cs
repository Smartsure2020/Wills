namespace WillApp.Server.DataAccess.Dtos;

public sealed class CalculationItemDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int CalculationItemTypeId { get; set; }
    public string CalculationItemType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? Value { get; set; }
}