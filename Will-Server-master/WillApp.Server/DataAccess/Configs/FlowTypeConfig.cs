using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class FlowTypeConfig : IEntityTypeConfiguration<FlowType>
{
    public void Configure(EntityTypeBuilder<FlowType> builder)
    {
        builder.ToTable(NpgTable.FlowType);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.Description)
            .HasColumnName(NpgColumn.Descriptor);

        builder.HasMany(c => c.Flows)
            .WithOne(c => c.FlowType);
    }
}