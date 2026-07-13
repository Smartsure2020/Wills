namespace WillApp.Server.DataAccess.Entities;

public sealed class CustomerRelation
{
    public int CustomerId { get; set; }
    public int RelationId { get; set; }

    public Customer Customer { get; set; }
    public Relation Relation { get; set; }
}