namespace WillApp.Server.DataAccess.Dtos;

// Deliberately minimal: the broad customer list must not include ID numbers, income, donor
// data, family detail, or wishes. Full sensitive fields are only available through the
// per-record, authorized Customer/Get endpoint (CustomerDetailQuery / MapToDetailedCustomerDto).
public sealed class CustomerListItemDto
{
    public int Id { get; init; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Broker { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int IntakeStatus { get; set; }
    public DateTime DateCreated { get; set; }
}
