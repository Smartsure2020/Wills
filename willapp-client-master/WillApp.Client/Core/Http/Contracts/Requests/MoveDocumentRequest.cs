namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class MoveDocumentRequest
{
    public long ParentId { get; set; }
    public List<long> Documents { get; set; } = [];
}