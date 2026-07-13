namespace WillApp.Server.DataAccess.Entities;

public sealed class DocumentTemplate
{
    public long Id { get; init; }
    public long ParentId { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public bool IsFolder { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }

    public DocumentTemplate Parent { get; set; }

    public ICollection<DocumentTemplate> Children { get; set; } = new HashSet<DocumentTemplate>();
}