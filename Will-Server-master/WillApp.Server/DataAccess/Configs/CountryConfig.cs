using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class CountryConfig : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable(NpgTable.Country);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.Description)
            .HasColumnName(NpgColumn.Descriptor);

        builder.HasMany(c => c.Customers)
            .WithOne(c => c.CountryOfOrigin);
    }
}