namespace WillApp.Server.Controllers.Customers.Commands.Assign;

public sealed class AssignRequest
{
    public int CustomerId { get; set; }
    public string UserId { get; set; } = string.Empty;
}