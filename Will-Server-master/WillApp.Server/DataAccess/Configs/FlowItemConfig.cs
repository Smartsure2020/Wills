using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class FlowItemConfig : IEntityTypeConfiguration<FlowItem>
{
    public void Configure(EntityTypeBuilder<FlowItem> builder)
    {
        builder.ToTable(NpgTable.FlowItem);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.FlowControlId)
            .HasColumnName(NpgColumn.FlowControlId);

        builder.Property(c => c.FlowControlItemId)
            .HasColumnName(NpgColumn.FlowControlItemId);

        builder.Property(c => c.CheckedBy)
            .HasColumnName(NpgColumn.CheckedBy);

        builder.Property(c => c.CheckedDate)
            .HasColumnName(NpgColumn.CheckedDate);

        builder.Property(c => c.Applicable)
            .HasColumnName(NpgColumn.Applicable);

        builder.Property(c => c.OrderBy)
            .HasColumnName(NpgColumn.OrderBy);

        builder.HasOne(c => c.Checker)
            .WithMany(c => c.FlowItems)
            .HasForeignKey(c => c.CheckedBy);

        builder.HasOne(c => c.FlowControl)
            .WithMany(c => c.FlowItems)
            .HasForeignKey(c => c.FlowControlId);

        builder.HasOne(c => c.FlowControlItem)
            .WithMany(c => c.FlowItems)
            .HasForeignKey(c => c.FlowControlItemId);

        builder.HasMany(c => c.FlowItemDocuments)
            .WithOne(c => c.FlowItem);
    }
}