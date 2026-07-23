namespace WillApp.Server.DataAccess.Enums;

// Approved status model (Gate 5B2B): exactly three states. Do not add InProgress.
public enum ChecklistItemStatus
{
    ToDo = 0,
    Done = 1,
    NotApplicable = 2
}

// Approved display labels for ChecklistItemStatus. The raw enum name ("NotApplicable", "ToDo")
// must never be shown to end users -- the approved management wording is "Not Applicable",
// "To Do", "Done". Kept beside the enum so any code that surfaces status text (server responses,
// audit history rows, log messages that reach the UI) can resolve the approved label directly
// without duplicating the mapping.
public static class ChecklistItemStatusText
{
    public const string ToDo = "To Do";
    public const string Done = "Done";
    public const string NotApplicable = "Not Applicable";

    public static string For(ChecklistItemStatus status) => status switch
    {
        ChecklistItemStatus.ToDo => ToDo,
        ChecklistItemStatus.Done => Done,
        ChecklistItemStatus.NotApplicable => NotApplicable,
        _ => status.ToString()
    };

    public static string For(int status) => Enum.IsDefined(typeof(ChecklistItemStatus), status)
        ? For((ChecklistItemStatus)status)
        : status.ToString();
}
