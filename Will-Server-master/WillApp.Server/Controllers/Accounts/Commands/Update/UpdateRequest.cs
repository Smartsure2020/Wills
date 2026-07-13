namespace WillApp.Server.Controllers.Accounts.Commands.Update;

public sealed class UpdateRequest
{
    public string Id { get; set; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string ContactNumber { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool ManageAll { get; set; }
}