namespace WillApp.Client.Core.Models;

public sealed class DocumentDto
{
    public long VersionId { get; set; }
    public long DocumentId { get; set; }
    public int CustomerId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int VersionNumber { get; set; }
    public DateTime DateCreated { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public bool IsFolder { get; set; }
}
