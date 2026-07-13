namespace WillApp.Server.Controllers.Accounts.Queries.GetBrokers;

public sealed class BrokerRequest : PagedBase
{
    public int AccountTypeId { get; init; }
    public string SearchText { get; init; } = string.Empty;
}