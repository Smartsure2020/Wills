namespace WillApp.Server.DataAccess.Entities;

// Insert-only. No update/delete path is exposed anywhere in the application.
public sealed class ChecklistItemHistory
{
    public long Id { get; init; }
    public int ChecklistInstanceItemId { get; set; }
    public int? PreviousStatus { get; set; }
    public int NewStatus { get; set; }
    public string ActorAccountId { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
    public string? Notes { get; set; }
    public string? CorrelationId { get; set; }

    public ChecklistInstanceItem ChecklistInstanceItem { get; set; }
    public Account Actor { get; set; }
}
