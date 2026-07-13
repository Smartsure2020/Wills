namespace WillApp.Server.DataAccess.Entities;

public sealed class Wishes
{
    public int Id { get; init; }
    public string Description { get; set; } = string.Empty;

    public ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();
}