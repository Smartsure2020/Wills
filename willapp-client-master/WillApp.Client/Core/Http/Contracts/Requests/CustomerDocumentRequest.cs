namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class CustomerDocumentRequest
{
    public int CustomerId { get; init; }
    public long ParentId { get; init; }
}