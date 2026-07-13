namespace WillApp.Server.Controllers.Documents.Commands.AddTemplate;

public sealed class AddTemplateItemRequest
{
    public long ParentId { get; set; }
    public string FolderName { get; set; } = string.Empty;
}