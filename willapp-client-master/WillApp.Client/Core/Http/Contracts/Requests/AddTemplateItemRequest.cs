namespace WillApp.Client.Core.Http.Contracts.Requests;

public sealed class AddTemplateItemRequest
{
    public long ParentId { get; set; }
    public string FolderName { get; set; } = string.Empty;
}