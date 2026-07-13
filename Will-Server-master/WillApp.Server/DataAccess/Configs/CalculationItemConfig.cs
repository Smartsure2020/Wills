using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class CalculationItemConfig : IEntityTypeConfiguration<CalculationItem>
{
    public void Configure(EntityTypeBuilder<CalculationItem> builder)
    {
        builder.ToTable("calculation_item");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.CustomerId)
            .HasColumnName(NpgColumn.CustomerId);

        builder.Property(c => c.CalculationItemTypeId)
            .HasColumnName("calculation_item_type_id");

        builder.Property(c => c.Description)
            .HasColumnName("description");

        builder.Property(c => c.Value)
            .HasColumnName("value");

        builder.HasOne(c => c.CalculationItemType)
            .WithMany(c => c.CalculationItems)
            .HasForeignKey(c => c.CalculationItemTypeId);

        builder.HasOne(c => c.Customer)
            .WithMany(c => c.CalculationItems)
            .HasForeignKey(c => c.CustomerId);
    }
}