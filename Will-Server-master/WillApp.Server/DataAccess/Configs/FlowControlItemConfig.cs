using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class FlowControlItemConfig : IEntityTypeConfiguration<FlowControlItem>
{
    public void Configure(EntityTypeBuilder<FlowControlItem> builder)
    {
        builder.ToTable(NpgTable.FlowControlItem);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.FlowTypeId)
            .HasColumnName(NpgColumn.FlowTypeId);

        builder.Property(c => c.Abbreviation)
            .HasColumnName(NpgColumn.Abbreviation);

        builder.Property(c => c.Description)
            .HasColumnName(NpgColumn.Descriptor);

        builder.Property(c => c.OrderBy)
            .HasColumnName(NpgColumn.OrderBy);

        builder.HasOne(c => c.FlowType)
            .WithMany(c => c.FlowControlItems)
            .HasForeignKey(c => c.FlowTypeId);

        builder.HasMany(c => c.FlowItems)
            .WithOne(c => c.FlowControlItem);
    }
}