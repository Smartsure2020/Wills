namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class AssignRequest
{
    public int CustomerId { get; set; }
    public string UserId { get; set; } = string.Empty;
}