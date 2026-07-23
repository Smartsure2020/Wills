namespace WillApp.Client.Core.Models;

public sealed class CustomerListItemDto
{
    public int Id { get; init; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Broker { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public IntakeStatus IntakeStatus { get; set; }
    public DateTime DateCreated { get; set; }
}
