using WillApp.Server.Shared.Primitives;

namespace WillApp.Server.Controllers.Documents.Commands.UploadDocument;

public sealed class UploadDocumentRequest
{
    public int ParentId { get; init; }
    public int CustomerId { get; init; }
    public int FlowItemId { get; init; }
    public string DocumentName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public bool IsFolder { get; init; }
    public bool InVault { get; init; }
    public CommonFileItem FileInfo { get; init; } = new();
}