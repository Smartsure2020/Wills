using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class CustomerIntakeHistoryConfig : IEntityTypeConfiguration<CustomerIntakeHistory>
{
    public void Configure(EntityTypeBuilder<CustomerIntakeHistory> builder)
    {
        builder.ToTable(NpgTable.CustomerIntakeHistory);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.CustomerId)
            .HasColumnName(NpgColumn.CustomerIntakeHistory.CustomerId);

        builder.Property(c => c.PreviousStatus)
            .HasColumnName(NpgColumn.CustomerIntakeHistory.PreviousStatus);

        builder.Property(c => c.NewStatus)
            .HasColumnName(NpgColumn.CustomerIntakeHistory.NewStatus);

        builder.Property(c => c.ActorAccountId)
            .HasColumnName(NpgColumn.CustomerIntakeHistory.ActorAccountId);

        builder.Property(c => c.OccurredAt)
            .HasColumnName(NpgColumn.CustomerIntakeHistory.OccurredAt);

        builder.Property(c => c.ChangeSummary)
            .HasColumnName(NpgColumn.CustomerIntakeHistory.ChangeSummary);

        builder.HasOne(c => c.Customer)
            .WithMany()
            .HasForeignKey(c => c.CustomerId);

        builder.HasOne(c => c.Actor)
            .WithMany()
            .HasForeignKey(c => c.ActorAccountId)
            .IsRequired(false);

        builder.HasIndex(c => c.CustomerId);
    }
}
