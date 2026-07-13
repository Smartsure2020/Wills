namespace WillApp.Server.DataAccess.Entities;

public sealed class CalculationItem
{
    public int Id { get; set; }
    public int CalculationItemTypeId { get; set; }
    public int CustomerId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Value { get; set; }

    public CalculationItemType CalculationItemType { get; set; }
    public Customer Customer { get; set; }
}