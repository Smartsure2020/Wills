using WillApp.Server.DataAccess.Enums;

namespace WillApp.Server.Controllers.EstateMatters;

public sealed record ChecklistProgress(
    int ToDoCount,
    int DoneCount,
    int NotApplicableCount,
    int ApplicableTotal,
    decimal? ApplicableCompletionPercent);

// Pure, DB-free progress calculation (TASK 6). Not Applicable is excluded from the denominator;
// when every item is Not Applicable, ApplicableCompletionPercent is null (a defined neutral
// state), never a divide-by-zero.
public static class ChecklistProgressCalculator
{
    public static ChecklistProgress Calculate(IReadOnlyCollection<int> itemStatuses)
    {
        var toDo = itemStatuses.Count(s => s == (int)ChecklistItemStatus.ToDo);
        var done = itemStatuses.Count(s => s == (int)ChecklistItemStatus.Done);
        var notApplicable = itemStatuses.Count(s => s == (int)ChecklistItemStatus.NotApplicable);

        var applicableTotal = toDo + done;
        decimal? percent = applicableTotal == 0
            ? null
            : Math.Round(done * 100m / applicableTotal, 1);

        return new ChecklistProgress(toDo, done, notApplicable, applicableTotal, percent);
    }
}
