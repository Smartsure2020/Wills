namespace WillApp.Server.DataAccess.Entities;

public sealed class MaritalStatus
{
    public int Id { get; init; }
    public string Description { get; set; } = string.Empty;

    public ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();
}