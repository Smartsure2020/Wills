using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class CustomerWishesConfig : IEntityTypeConfiguration<CustomerWishes>
{
    public void Configure(EntityTypeBuilder<CustomerWishes> builder)
    {
        builder.ToTable(NpgTable.CustomerWishes);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.CustomerId)
            .HasColumnName(NpgColumn.CustomerId);

        builder.Property(c => c.FuneralMethod)
            .HasColumnName(NpgColumn.CustomerWishes.FuneralMethod);

        builder.Property(c => c.LivingWill)
            .HasColumnName(NpgColumn.CustomerWishes.LivingWill);

        builder.Property(c => c.Memorial)
            .HasColumnName(NpgColumn.CustomerWishes.Memorial);

        builder.HasIndex(c => c.CustomerId)
            .IsUnique();

        builder.HasOne(c => c.Customer)
            .WithOne(c => c.CustomerWishes)
            .HasForeignKey<CustomerWishes>(c => c.CustomerId);
    }
}
