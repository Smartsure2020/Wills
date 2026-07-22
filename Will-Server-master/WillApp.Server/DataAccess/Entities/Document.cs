namespace WillApp.Server.DataAccess.Entities;

public sealed class Document
{
    public long Id { get; init; }
    public long ParentId { get; set; }
    public int CustomerId { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public string InternalName { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public bool IsFolder { get; set; }
    public bool InVault { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public bool Active { get; set; }

    public Account CreatedByAccount { get; set; }
    public Customer Customer { get; set; }
    public Document Parent { get; set; }

    public ICollection<Document> Children { get; set; } = new HashSet<Document>();
    public ICollection<FlowItemDocument> FlowItemDocuments { get; set; } = new HashSet<FlowItemDocument>();
    public ICollection<ChecklistItemDocument> ChecklistItemDocuments { get; set; } = new HashSet<ChecklistItemDocument>();
    public ICollection<DocumentVersion> Versions { get; set; } = new HashSet<DocumentVersion>();
}