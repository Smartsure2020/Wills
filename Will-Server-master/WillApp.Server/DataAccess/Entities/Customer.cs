namespace WillApp.Server.DataAccess.Entities;

public sealed class Customer
{
    public int Id { get; init; }
    public int? CountryId { get; set; }
    public int? MartialStatusId { get; set; }
    public int? WishesId { get; set; }
    public string AssignedTo { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Initial { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MaidenName { get; set; } = string.Empty;
    public string IDNumber { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string Occupation { get; set; } = string.Empty;
    public string HighestEducation { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }
    public bool? IsSmoker { get; set; }
    public bool RegisteredDonor { get; set; }
    public bool WillDonate { get; set; }
    public bool Active { get; set; }
    public DateTime DateOfBirth { get; set; }
    public DateTime DateCreated { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    public int IntakeStatus { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public string? SubmittedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int RowVersion { get; set; } = 1;

    public bool? ElevateExecutorNominated { get; set; }
    public bool? OtherExecutorNominated { get; set; }
    public string? OtherExecutorName { get; set; }
    public string? OtherExecutorRelationship { get; set; }

    public Account CreatedByAccount { get; set; }
    public Country CountryOfOrigin { get; set; }
    public MaritalStatus MaritalStatus { get; set; }
    public Wishes Wishes { get; set; }
    public NextOfKin NextOfKin { get; set; }
    public CustomerWishes CustomerWishes { get; set; }

    public ICollection<CalculationItem> CalculationItems { get; set; } = new HashSet<CalculationItem>();
    public ICollection<CustomerRelation> CustomerRelations { get; set; } = new HashSet<CustomerRelation>();
    public ICollection<Document> Documents { get; set; } = new HashSet<Document>();
    public ICollection<Flow> Flows { get; set; } = new HashSet<Flow>();
    public ICollection<FlowControl> FlowControls { get; set; } = new HashSet<FlowControl>();
    public ICollection<EstateMatter> EstateMatters { get; set; } = new HashSet<EstateMatter>();
    public ICollection<EstateCalculationSnapshot> EstateCalculationSnapshots { get; set; } = new HashSet<EstateCalculationSnapshot>();
}
