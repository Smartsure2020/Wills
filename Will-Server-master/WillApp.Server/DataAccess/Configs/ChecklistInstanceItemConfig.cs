using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class ChecklistInstanceItemConfig : IEntityTypeConfiguration<ChecklistInstanceItem>
{
    public void Configure(EntityTypeBuilder<ChecklistInstanceItem> builder)
    {
        builder.ToTable(NpgTable.ChecklistInstanceItem);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.ChecklistInstanceId)
            .HasColumnName(NpgColumn.ChecklistInstance.ChecklistInstanceId);

        builder.Property(c => c.TemplateItemId)
            .HasColumnName(NpgColumn.ChecklistTemplateItem.TemplateItemId);

        builder.Property(c => c.Status)
            .HasColumnName(NpgColumn.ChecklistInstanceItem.Status)
            .HasDefaultValue(0);

        builder.Property(c => c.StatusDate)
            .HasColumnName(NpgColumn.ChecklistInstanceItem.StatusDate);

        builder.Property(c => c.AssignedTo)
            .HasColumnName(NpgColumn.AssignedTo);

        builder.Property(c => c.ActorAccountId)
            .HasColumnName(NpgColumn.ChecklistInstanceItem.ActorAccountId);

        builder.Property(c => c.Notes)
            .HasColumnName("notes");

        builder.Property(c => c.NotApplicableReason)
            .HasColumnName(NpgColumn.ChecklistInstanceItem.NotApplicableReason);

        builder.Property(c => c.CompletedAt)
            .HasColumnName(NpgColumn.ChecklistInstanceItem.CompletedAt);

        builder.Property(c => c.RowVersion)
            .HasColumnName(NpgColumn.RowVersion)
            .HasDefaultValue(1);

        builder.HasIndex(c => new { c.ChecklistInstanceId, c.TemplateItemId }).IsUnique();

        builder.HasOne(c => c.AssignedToAccount)
            .WithMany()
            .HasForeignKey(c => c.AssignedTo)
            .IsRequired(false);

        builder.HasOne(c => c.ActorAccount)
            .WithMany()
            .HasForeignKey(c => c.ActorAccountId)
            .IsRequired(false);

        builder.HasMany(c => c.History)
            .WithOne(c => c.ChecklistInstanceItem)
            .HasForeignKey(c => c.ChecklistInstanceItemId);

        builder.HasMany(c => c.Documents)
            .WithOne(c => c.ChecklistInstanceItem)
            .HasForeignKey(c => c.ChecklistInstanceItemId);
    }
}
