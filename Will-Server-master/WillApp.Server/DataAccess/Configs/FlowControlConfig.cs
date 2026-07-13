using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class FlowControlConfig : IEntityTypeConfiguration<FlowControl>
{
    public void Configure(EntityTypeBuilder<FlowControl> builder)
    {
        builder.ToTable(NpgTable.FlowControl);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.FlowTypeId)
            .HasColumnName(NpgColumn.FlowTypeId);

        builder.Property(c => c.AssignedTo)
            .HasColumnName(NpgColumn.AssignedTo);

        builder.Property(c => c.CustomerId)
            .HasColumnName(NpgColumn.CustomerId);

        builder.Property(c => c.Completed)
            .HasColumnName(NpgColumn.Completed);

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.Property(c => c.CreatedBy)
            .HasColumnName(NpgColumn.CreatedBy);

        builder.HasOne(c => c.AssignedByAccount)
            .WithMany(c => c.AssignedFlowControls)
            .HasForeignKey(c => c.AssignedTo);

        builder.HasOne(c => c.Customer)
            .WithMany(c => c.FlowControls)
            .HasForeignKey(c => c.CustomerId);

        builder.HasOne(c => c.CreatedByAccount)
            .WithMany(c => c.CreatedFlowControls)
            .HasForeignKey(c => c.CreatedBy);

        builder.HasOne(c => c.FlowType)
            .WithMany(c => c.FlowControls)
            .HasForeignKey(c => c.FlowTypeId);

        builder.HasMany(c => c.FlowItems)
            .WithOne(c => c.FlowControl);
    }
}