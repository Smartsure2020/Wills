namespace WillApp.Server.DataAccess.Entities;

// Insert-only. No update/delete path is exposed anywhere in the application. Records the
// will-intake status lifecycle (submit/reopen) plus a summary of what changed on each
// post-submission edit, per the Gate 5B2A audit-trail requirement.
public sealed class CustomerIntakeHistory
{
    public long Id { get; init; }
    public int CustomerId { get; set; }
    public int? PreviousStatus { get; set; }
    public int NewStatus { get; set; }
    public string ActorAccountId { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
    public string? ChangeSummary { get; set; }

    public Customer Customer { get; set; }
    public Account Actor { get; set; }
}
