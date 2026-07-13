namespace WillApp.Server.DataAccess.Dtos;

public sealed class DropdownBase
{
    public int Id { get; init; }
    public string Description { get; set; } = string.Empty;
}