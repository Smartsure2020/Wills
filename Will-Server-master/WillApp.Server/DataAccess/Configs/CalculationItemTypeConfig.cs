using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class CalculationItemTypeConfig : IEntityTypeConfiguration<CalculationItemType>
{
    public void Configure(EntityTypeBuilder<CalculationItemType> builder)
    {
        builder.ToTable("calculation_item_type");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.Description)
            .HasColumnName("description");

        builder.HasMany(c => c.CalculationItems)
            .WithOne(c => c.CalculationItemType);
    }
}