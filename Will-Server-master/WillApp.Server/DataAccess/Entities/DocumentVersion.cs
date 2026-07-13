namespace WillApp.Server.DataAccess.Entities;

public sealed class DocumentVersion
{
    public long VersionId { get; set; }
    public long DocumentId { get; set; }
    public int VersionNumber { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    public Account CreatedByAccount { get; set; }
    public Document Document { get; set; }
}