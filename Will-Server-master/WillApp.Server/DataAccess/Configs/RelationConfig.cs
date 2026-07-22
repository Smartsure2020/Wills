using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class RelationConfig : IEntityTypeConfiguration<Relation>
{
    public void Configure(EntityTypeBuilder<Relation> builder)
    {
        builder.ToTable(NpgTable.Relation);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.RelationTypeId)
            .HasColumnName(NpgColumn.RelationTypeId);

        builder.Property(c => c.Title)
            .HasColumnName(NpgColumn.Title);

        builder.Property(c => c.Initial)
            .HasColumnName(NpgColumn.Initial);

        builder.Property(c => c.FirstName)
            .HasColumnName(NpgColumn.FirstName);

        builder.Property(c => c.LastName)
            .HasColumnName(NpgColumn.LastName);

        builder.Property(c => c.MaidenName)
            .HasColumnName(NpgColumn.MaidenName);

        builder.Property(c => c.DateOfBirth)
            .HasColumnName(NpgColumn.DateOfBirth);

        builder.Property(c => c.IDNumber)
            .HasColumnName(NpgColumn.IDNumber);

        builder.Property(c => c.ContactNumber)
            .HasColumnName(NpgColumn.ContactNumber);

        builder.Property(c => c.Email)
            .HasColumnName(NpgColumn.Email);

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.Property(c => c.CreatedBy)
            .HasColumnName(NpgColumn.CreatedBy);

        builder.HasOne(c => c.CreatedByAccount)
            .WithMany(c => c.Relations)
            .HasForeignKey(c => c.CreatedBy);

        builder.HasOne(c => c.RelationType)
            .WithMany(c => c.Relations)
            .HasForeignKey(c => c.RelationTypeId);

        builder.HasMany(c => c.CustomerRelations)
            .WithOne(c => c.Relation);
    }
}
