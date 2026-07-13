namespace WillApp.Server.Controllers.Accounts.Commands.Create;

public sealed class CreateAccountRequest
{
    public int? CustomerId { get; set; }
    public int AccountTypeId { get; init; }
    public string KeycloakId { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string ContactNumber { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool ManageAll { get; set; }
}