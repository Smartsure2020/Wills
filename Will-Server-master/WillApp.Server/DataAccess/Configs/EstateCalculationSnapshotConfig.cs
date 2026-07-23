using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class EstateCalculationSnapshotConfig : IEntityTypeConfiguration<EstateCalculationSnapshot>
{
    public void Configure(EntityTypeBuilder<EstateCalculationSnapshot> builder)
    {
        builder.ToTable(NpgTable.EstateCalculationSnapshot);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName(NpgColumn.Id);
        builder.Property(c => c.RulesetId).HasColumnName(NpgColumn.EstateCalculatorRuleset.RulesetId);
        builder.Property(c => c.CustomerId).HasColumnName(NpgColumn.CustomerId);
        builder.Property(c => c.EstateMatterId).HasColumnName(NpgColumn.EstateMatter.EstateMatterId);
        builder.Property(c => c.CreatedBy).HasColumnName(NpgColumn.CreatedBy);
        builder.Property(c => c.DateCreated).HasColumnName(NpgColumn.DateCreated);
        builder.Property(c => c.Label).HasColumnName(NpgColumn.EstateCalculationSnapshot.Label);
        builder.Property(c => c.InputJson).HasColumnName(NpgColumn.EstateCalculationSnapshot.InputJson);
        builder.Property(c => c.OutputJson).HasColumnName(NpgColumn.EstateCalculationSnapshot.OutputJson);
        builder.Property(c => c.WorkbookSha256).HasColumnName(NpgColumn.EstateCalculationSnapshot.WorkbookSha256);

        builder.HasOne(c => c.Customer)
            .WithMany(c => c.EstateCalculationSnapshots)
            .HasForeignKey(c => c.CustomerId)
            .IsRequired(false);

        builder.HasOne(c => c.EstateMatter)
            .WithMany(c => c.EstateCalculationSnapshots)
            .HasForeignKey(c => c.EstateMatterId)
            .IsRequired(false);

        builder.HasOne(c => c.CreatedByAccount)
            .WithMany()
            .HasForeignKey(c => c.CreatedBy)
            .IsRequired(false);

        builder.HasIndex(c => c.CustomerId);
        builder.HasIndex(c => c.EstateMatterId);
    }
}
