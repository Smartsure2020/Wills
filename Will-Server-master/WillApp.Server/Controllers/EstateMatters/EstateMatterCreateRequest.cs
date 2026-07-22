namespace WillApp.Server.Controllers.EstateMatters;

public sealed class EstateMatterCreateRequest
{
    public int CustomerId { get; set; }
    public string MatterReference { get; set; } = string.Empty;

    // When true, bypasses the "existing open matter" conflict check -- used only after the
    // client has shown the user an explicit confirmation prompt (TASK 4).
    public bool ConfirmDuplicate { get; set; }
}

public sealed class EstateMatterAssignRequest
{
    public int EstateMatterId { get; set; }
    public string OwnerAccountId { get; set; } = string.Empty;
    public int RowVersion { get; set; }
}

public sealed class EstateMatterCloseRequest
{
    public int EstateMatterId { get; set; }
    public int RowVersion { get; set; }
}

public sealed class ChecklistItemTransitionRequest
{
    public int ChecklistInstanceItemId { get; set; }
    public int Status { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public string? Notes { get; set; }
    public string? NotApplicableReason { get; set; }
    public string? AssignedTo { get; set; }
    public int RowVersion { get; set; }
}

public sealed class LinkChecklistDocumentRequest
{
    public int ChecklistInstanceItemId { get; set; }
    public long DocumentId { get; set; }
}
