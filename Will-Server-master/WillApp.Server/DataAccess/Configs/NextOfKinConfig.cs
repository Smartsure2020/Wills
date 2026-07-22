using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class NextOfKinConfig : IEntityTypeConfiguration<NextOfKin>
{
    public void Configure(EntityTypeBuilder<NextOfKin> builder)
    {
        builder.ToTable(NpgTable.NextOfKin);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.CustomerId)
            .HasColumnName(NpgColumn.CustomerId);

        builder.Property(c => c.Name)
            .HasColumnName(NpgColumn.NextOfKin.Name);

        builder.Property(c => c.CellNumber)
            .HasColumnName(NpgColumn.NextOfKin.CellNumber);

        builder.Property(c => c.EmailAddress)
            .HasColumnName(NpgColumn.NextOfKin.EmailAddress);

        builder.Property(c => c.Relationship)
            .HasColumnName(NpgColumn.NextOfKin.Relationship);

        builder.HasIndex(c => c.CustomerId)
            .IsUnique();

        builder.HasOne(c => c.Customer)
            .WithOne(c => c.NextOfKin)
            .HasForeignKey<NextOfKin>(c => c.CustomerId);
    }
}
