namespace WillApp.Client.Core.Models;

public sealed class DocumentVersionDto
{
    public long DocumentId { get; set; }
    public long VersionId { get; set; }
    public int VersionNumber { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
}
