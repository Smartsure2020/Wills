using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class EstateMatterConfig : IEntityTypeConfiguration<EstateMatter>
{
    public void Configure(EntityTypeBuilder<EstateMatter> builder)
    {
        builder.ToTable(NpgTable.EstateMatter);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.CustomerId)
            .HasColumnName(NpgColumn.CustomerId);

        builder.Property(c => c.MatterReference)
            .HasColumnName(NpgColumn.EstateMatter.MatterReference);

        builder.Property(c => c.Status)
            .HasColumnName(NpgColumn.EstateMatter.Status)
            .HasDefaultValue(0);

        builder.Property(c => c.OpenedDate)
            .HasColumnName(NpgColumn.EstateMatter.OpenedDate);

        builder.Property(c => c.ClosedDate)
            .HasColumnName(NpgColumn.EstateMatter.ClosedDate);

        builder.Property(c => c.AssignedOwner)
            .HasColumnName(NpgColumn.EstateMatter.AssignedOwner);

        builder.Property(c => c.CreatedBy)
            .HasColumnName(NpgColumn.CreatedBy);

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.Property(c => c.UpdatedAt)
            .HasColumnName(NpgColumn.UpdatedAt);

        builder.Property(c => c.RowVersion)
            .HasColumnName(NpgColumn.RowVersion)
            .HasDefaultValue(1);

        builder.HasOne(c => c.Customer)
            .WithMany(c => c.EstateMatters)
            .HasForeignKey(c => c.CustomerId);

        builder.HasOne(c => c.CreatedByAccount)
            .WithMany()
            .HasForeignKey(c => c.CreatedBy)
            .IsRequired(false);

        builder.HasOne(c => c.AssignedOwnerAccount)
            .WithMany()
            .HasForeignKey(c => c.AssignedOwner)
            .IsRequired(false);

        builder.HasMany(c => c.ChecklistInstances)
            .WithOne(c => c.EstateMatter)
            .HasForeignKey(c => c.EstateMatterId);
    }
}
