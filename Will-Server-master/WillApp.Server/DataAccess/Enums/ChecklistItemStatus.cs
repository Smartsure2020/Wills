namespace WillApp.Server.DataAccess.Enums;

// Approved status model (Gate 5B2B): exactly three states. Do not add InProgress.
public enum ChecklistItemStatus
{
    ToDo = 0,
    Done = 1,
    NotApplicable = 2
}
