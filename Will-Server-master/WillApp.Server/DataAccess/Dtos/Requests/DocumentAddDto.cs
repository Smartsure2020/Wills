using WillApp.Server.Shared.Primitives;

namespace WillApp.Server.DataAccess.Dtos.Requests;

public sealed class DocumentAddDto
{
    public DocumentAddDto(long parentId, int customerId, int flowItemId, bool isFolder, bool inVault,
        string documentName, string password, CommonFileItem commonFileItem)
    {
        ParentId = parentId;
        CustomerId = customerId;
        FlowItemId = flowItemId;
        IsFolder = isFolder;
        InVault = inVault;
        DocumentName = documentName;
        Password = password;
        FileInfo = commonFileItem;
    }

    public long ParentId { get; init; }
    public int CustomerId { get; init; }
    public int FlowItemId { get; init; }
    public string DocumentName { get; init; }
    public string Password { get; init; }
    public bool IsFolder { get; init; }
    public bool InVault { get; init; }
    public CommonFileItem FileInfo { get; init; }
}