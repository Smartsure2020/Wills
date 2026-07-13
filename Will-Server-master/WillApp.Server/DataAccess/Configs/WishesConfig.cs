using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class WishesConfig : IEntityTypeConfiguration<Wishes>
{
    public void Configure(EntityTypeBuilder<Wishes> builder)
    {
        builder.ToTable(NpgTable.Wishes);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.Description)
            .HasColumnName(NpgColumn.Descriptor);

        builder.HasMany(c => c.Customers)
            .WithOne(c => c.Wishes);
    }
}