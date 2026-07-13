namespace WillApp.Server.Controllers.Documents.Queries.Templates;

public sealed class TemplatesRequest
{
    public int CustomerId { get; init; }
    public long ParentId { get; init; }
}