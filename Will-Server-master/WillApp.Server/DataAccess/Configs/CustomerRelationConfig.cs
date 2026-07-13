using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class CustomerRelationConfig : IEntityTypeConfiguration<CustomerRelation>
{
    public void Configure(EntityTypeBuilder<CustomerRelation> builder)
    {
        builder.ToTable(NpgTable.CustomerRelation);

        builder.HasKey(c => new { c.CustomerId, c.RelationId });

        builder.Property(c => c.CustomerId)
            .HasColumnName(NpgColumn.CustomerId);

        builder.Property(c => c.RelationId)
            .HasColumnName(NpgColumn.RelationId);

        builder.HasOne(c => c.Customer)
            .WithMany(c => c.CustomerRelations)
            .HasForeignKey(c => c.CustomerId);

        builder.HasOne(c => c.Relation)
            .WithMany(c => c.CustomerRelations)
            .HasForeignKey(c => c.RelationId);
    }
}