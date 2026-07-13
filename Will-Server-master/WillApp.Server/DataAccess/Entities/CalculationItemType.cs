namespace WillApp.Server.DataAccess.Entities;

public sealed class CalculationItemType
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;

    public ICollection<CalculationItem> CalculationItems { get; set; } = new HashSet<CalculationItem>();
}