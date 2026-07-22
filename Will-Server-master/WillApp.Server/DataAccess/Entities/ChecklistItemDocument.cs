namespace WillApp.Server.DataAccess.Entities;

// Links an already-authorized Document row to a checklist item. Not an upload endpoint: the
// Document must already exist and belong to the same customer as the Estate Matter.
public sealed class ChecklistItemDocument
{
    public int ChecklistInstanceItemId { get; set; }
    public long DocumentId { get; set; }

    public ChecklistInstanceItem ChecklistInstanceItem { get; set; }
    public Document Document { get; set; }
}
