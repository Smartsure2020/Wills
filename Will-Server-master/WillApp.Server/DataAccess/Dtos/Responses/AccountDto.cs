namespace WillApp.Server.DataAccess.Dtos;

public sealed class AccountDto
{
    public string AccountId { get; set; } = string.Empty;
    public int AccountTypeId { get; set; }
    public int CustomerId { get; set; }
    public string AccountType { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public bool ManageAll { get; set; }
}