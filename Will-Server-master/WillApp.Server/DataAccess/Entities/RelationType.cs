namespace WillApp.Server.DataAccess.Entities;

public sealed class RelationType
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;

    public ICollection<Relation> Relations { get; set; } = new HashSet<Relation>();
}