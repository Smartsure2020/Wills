namespace WillApp.Server.DataAccess.Entities;

public sealed class CustomerWishes
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string FuneralMethod { get; set; } = string.Empty;
    public bool LivingWill { get; set; }
    public bool Memorial { get; set; }

    public Customer Customer { get; set; }
}
