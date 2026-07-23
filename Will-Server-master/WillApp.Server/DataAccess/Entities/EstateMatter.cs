namespace WillApp.Server.DataAccess.Entities;

public sealed class EstateMatter
{
    public int Id { get; init; }
    public int CustomerId { get; set; }
    public string MatterReference { get; set; } = string.Empty;
    public int Status { get; set; }
    public DateTime OpenedDate { get; set; }
    public DateTime? ClosedDate { get; set; }
    public string? AssignedOwner { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int RowVersion { get; set; } = 1;

    public Customer Customer { get; set; }
    public Account CreatedByAccount { get; set; }
    public Account AssignedOwnerAccount { get; set; }

    public ICollection<ChecklistInstance> ChecklistInstances { get; set; } = new HashSet<ChecklistInstance>();
    public ICollection<EstateCalculationSnapshot> EstateCalculationSnapshots { get; set; } = new HashSet<EstateCalculationSnapshot>();
}
