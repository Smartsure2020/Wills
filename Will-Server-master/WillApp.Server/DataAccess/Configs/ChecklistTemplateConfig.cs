using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class ChecklistTemplateConfig : IEntityTypeConfiguration<ChecklistTemplate>
{
    public void Configure(EntityTypeBuilder<ChecklistTemplate> builder)
    {
        builder.ToTable(NpgTable.ChecklistTemplate);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.Code)
            .HasColumnName(NpgColumn.ChecklistTemplate.Code);

        builder.Property(c => c.Version)
            .HasColumnName(NpgColumn.ChecklistTemplate.Version);

        builder.Property(c => c.Title)
            .HasColumnName(NpgColumn.Title);

        builder.Property(c => c.EffectiveFrom)
            .HasColumnName(NpgColumn.ChecklistTemplate.EffectiveFrom);

        builder.Property(c => c.RetiredAt)
            .HasColumnName(NpgColumn.ChecklistTemplate.RetiredAt);

        builder.Property(c => c.ApprovalStatus)
            .HasColumnName(NpgColumn.ChecklistTemplate.ApprovalStatus)
            .HasDefaultValue(0);

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.Property(c => c.CreatedBy)
            .HasColumnName(NpgColumn.CreatedBy);

        builder.HasIndex(c => new { c.Code, c.Version }).IsUnique();

        builder.HasMany(c => c.Items)
            .WithOne(c => c.Template)
            .HasForeignKey(c => c.TemplateId);

        builder.HasMany(c => c.ChecklistInstances)
            .WithOne(c => c.Template)
            .HasForeignKey(c => c.TemplateId);
    }
}
