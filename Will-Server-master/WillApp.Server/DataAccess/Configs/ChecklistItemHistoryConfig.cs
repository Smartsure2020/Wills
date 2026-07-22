using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class ChecklistItemHistoryConfig : IEntityTypeConfiguration<ChecklistItemHistory>
{
    public void Configure(EntityTypeBuilder<ChecklistItemHistory> builder)
    {
        builder.ToTable(NpgTable.ChecklistItemHistory);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.ChecklistInstanceItemId)
            .HasColumnName(NpgColumn.ChecklistInstanceItem.ChecklistInstanceItemId);

        builder.Property(c => c.PreviousStatus)
            .HasColumnName(NpgColumn.ChecklistItemHistory.PreviousStatus);

        builder.Property(c => c.NewStatus)
            .HasColumnName(NpgColumn.ChecklistItemHistory.NewStatus);

        builder.Property(c => c.ActorAccountId)
            .HasColumnName(NpgColumn.ChecklistInstanceItem.ActorAccountId);

        builder.Property(c => c.OccurredAt)
            .HasColumnName(NpgColumn.ChecklistItemHistory.OccurredAt);

        builder.Property(c => c.Notes)
            .HasColumnName("notes");

        builder.Property(c => c.CorrelationId)
            .HasColumnName(NpgColumn.ChecklistItemHistory.CorrelationId);

        builder.HasOne(c => c.Actor)
            .WithMany()
            .HasForeignKey(c => c.ActorAccountId)
            .IsRequired(false);
    }
}
