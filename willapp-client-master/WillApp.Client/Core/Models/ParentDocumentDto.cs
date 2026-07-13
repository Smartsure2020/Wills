namespace WillApp.Client.Core.Models;

public sealed class ParentDocumentDto
{
    public long ParentId { get; set; }
    public string Parent { get; set; } = string.Empty;
    public bool HasOpenRequest { get; set; }
    public List<DocumentItemDto> Documents { get; set; } = [];
}

public sealed class DocumentItemDto
{
    public long Id { get; init; }
    public long ParentId { get; set; }
    public int CustomerId { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public bool IsFolder { get; set; }
    public bool InVault { get; set; }
    public string Password { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public int VersionNumber { get; set; }
    public DateTime DateCreated { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public bool Selected { get; set; }
}
