namespace WillApp.Server.DataAccess.Dtos.Requests;

public struct CustomerDocumentListRequest
{
    public CustomerDocumentListRequest(int customerId, long parentId)
    {
        CustomerId = customerId;
        ParentId = parentId;
    }

    public int CustomerId { get; private init; }
    public long ParentId { get; private init; }
}