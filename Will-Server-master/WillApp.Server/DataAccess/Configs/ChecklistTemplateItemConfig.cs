using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class ChecklistTemplateItemConfig : IEntityTypeConfiguration<ChecklistTemplateItem>
{
    public void Configure(EntityTypeBuilder<ChecklistTemplateItem> builder)
    {
        builder.ToTable(NpgTable.ChecklistTemplateItem);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.TemplateId)
            .HasColumnName(NpgColumn.ChecklistTemplate.TemplateId);

        builder.Property(c => c.SequenceNumber)
            .HasColumnName(NpgColumn.ChecklistTemplateItem.SequenceNumber);

        builder.Property(c => c.ActionVerb)
            .HasColumnName(NpgColumn.ChecklistTemplateItem.ActionVerb);

        builder.Property(c => c.Title)
            .HasColumnName(NpgColumn.Title);

        builder.Property(c => c.Note)
            .HasColumnName(NpgColumn.ChecklistTemplateItem.Note);

        builder.Property(c => c.LegalReviewStatus)
            .HasColumnName(NpgColumn.ChecklistTemplateItem.LegalReviewStatus)
            .HasDefaultValue(0);

        builder.Property(c => c.RuleMetadataJson)
            .HasColumnName(NpgColumn.ChecklistTemplateItem.RuleMetadataJson);

        builder.Property(c => c.Active)
            .HasColumnName(NpgColumn.Active)
            .HasDefaultValue(true);

        builder.HasIndex(c => new { c.TemplateId, c.SequenceNumber }).IsUnique();

        builder.HasMany(c => c.InstanceItems)
            .WithOne(c => c.TemplateItem)
            .HasForeignKey(c => c.TemplateItemId);
    }
}
