namespace WillApp.Server.DataAccess.Dtos;

public sealed class EstateMatterListItem
{
    public int Id { get; set; }
    public string MatterReference { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string Customer { get; set; } = string.Empty;
    public string? AssignedOwner { get; set; }
    public string? AssignedOwnerName { get; set; }
    public int Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public decimal? ApplicableCompletionPercent { get; set; }
    public DateTime OpenedDate { get; set; }
    public DateTime? LastMovementAt { get; set; }
}

public sealed class ChecklistItemResponse
{
    public int Id { get; set; }
    public int SequenceNumber { get; set; }
    public string ActionVerb { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Note { get; set; }
    public int LegalReviewStatus { get; set; }

    public int Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public DateTime? StatusDate { get; set; }

    public string? AssignedTo { get; set; }
    public string? AssignedToName { get; set; }

    public string? ActorAccountId { get; set; }
    public string? ActorDisplayName { get; set; }

    public string? Notes { get; set; }
    public string? NotApplicableReason { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int RowVersion { get; set; }
}

public sealed class ChecklistProgressResponse
{
    public int ToDoCount { get; set; }
    public int DoneCount { get; set; }
    public int NotApplicableCount { get; set; }
    public int ApplicableTotal { get; set; }
    public decimal? ApplicableCompletionPercent { get; set; }
}

public sealed class EstateMatterResponse
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Customer { get; set; } = string.Empty;
    public string MatterReference { get; set; } = string.Empty;
    public int Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public DateTime OpenedDate { get; set; }
    public DateTime? ClosedDate { get; set; }
    public string? AssignedOwner { get; set; }
    public string? AssignedOwnerName { get; set; }
    public int RowVersion { get; set; }

    public int ChecklistInstanceId { get; set; }
    public string TemplateCode { get; set; } = string.Empty;
    public int TemplateVersion { get; set; }

    public ChecklistProgressResponse Progress { get; set; } = new();
    public List<ChecklistItemResponse> Items { get; set; } = [];

    public string LegalReviewDisclaimer { get; set; } =
        "Timeframes, thresholds and fee percentages shown here are management-supplied and have not been independently verified as legal advice. No statutory deadlines or executor fees are calculated by this system.";
}

public sealed class ChecklistItemHistoryResponse
{
    public long Id { get; set; }
    public int? PreviousStatus { get; set; }
    public string? PreviousStatusText { get; set; }
    public int NewStatus { get; set; }
    public string NewStatusText { get; set; } = string.Empty;
    public string ActorAccountId { get; set; } = string.Empty;
    public string ActorDisplayName { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
    public string? Notes { get; set; }
}
