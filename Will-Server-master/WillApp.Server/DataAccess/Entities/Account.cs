namespace WillApp.Server.DataAccess.Entities;

public sealed class Account
{
    public string Id { get; init; } = string.Empty;
    public int AccountTypeId { get; set; }
    public int? CustomerId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public bool Active { get; set; }
    public bool ManageAll { get; set; }
    public DateTime DateCreated { get; set; }

    public AccountType AccountType { get; set; }

    public ICollection<Customer> CustomersCreated { get; set; } = new HashSet<Customer>();
    public ICollection<Document> Documents { get; set; } = new HashSet<Document>();
    public ICollection<DocumentVersion> DocumentVersions { get; set; } = new HashSet<DocumentVersion>();
    public ICollection<Flow> Flows { get; set; } = new HashSet<Flow>();
    public ICollection<FlowControl> AssignedFlowControls { get; set; } = new HashSet<FlowControl>();
    public ICollection<FlowControl> CreatedFlowControls { get; set; } = new HashSet<FlowControl>();
    public ICollection<FlowItem> FlowItems { get; set; } = new HashSet<FlowItem>();
    public ICollection<Relation> Relations { get; set; } = new HashSet<Relation>();
}