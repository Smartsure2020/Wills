namespace WillApp.Server.Controllers.Customers.Queries.CustomerDocumentsController;

public sealed class CustomerDocumentRequest
{
    public int CustomerId { get; init; }
    public long ParentId { get; init; }
}