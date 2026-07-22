namespace WillApp.Server.DataAccess.Entities;

public sealed class Relation
{
    public int Id { get; set; }
    public int RelationTypeId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Initial { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MaidenName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string IDNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    public Account CreatedByAccount { get; set; }
    public RelationType RelationType { get; set; }

    public ICollection<CustomerRelation> CustomerRelations { get; set; } = new HashSet<CustomerRelation>();
}
