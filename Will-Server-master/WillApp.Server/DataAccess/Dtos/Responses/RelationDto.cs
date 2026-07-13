namespace WillApp.Server.DataAccess.Dtos;

public sealed class RelationDto
{
    public int Id { get; set; }
    public int RelationTypeId { get; set; }
    public string RelationType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
}