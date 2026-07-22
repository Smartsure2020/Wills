using WillApp.Server.DataAccess.Enums;

namespace WillApp.Server.Controllers.EstateMatters;

// Pure, DB-free transition rules (TASK 5). Kept separate from the controller so the rule set is
// unit-testable without a database.
public static class ChecklistTransitionValidator
{
    public static IReadOnlyList<string> Validate(int requestedStatus, string? notApplicableReason)
    {
        var errors = new List<string>();

        if (!Enum.IsDefined(typeof(ChecklistItemStatus), requestedStatus))
        {
            errors.Add("Status must be ToDo, Done or NotApplicable.");
            return errors;
        }

        if (requestedStatus == (int)ChecklistItemStatus.NotApplicable && string.IsNullOrWhiteSpace(notApplicableReason))
        {
            errors.Add("A reason is required when marking an item Not Applicable.");
        }

        return errors;
    }

    // Whether completion fields (CompletedAt) should be stamped/cleared for a given transition.
    public static bool ShouldStampCompletedAt(int newStatus) => newStatus == (int)ChecklistItemStatus.Done;
}
