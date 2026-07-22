namespace WillApp.Server.DataAccess.Entities;

public sealed class NextOfKin
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CellNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;

    public Customer Customer { get; set; }
}
