using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class ChecklistInstanceConfig : IEntityTypeConfiguration<ChecklistInstance>
{
    public void Configure(EntityTypeBuilder<ChecklistInstance> builder)
    {
        builder.ToTable(NpgTable.ChecklistInstance);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.EstateMatterId)
            .HasColumnName(NpgColumn.EstateMatter.EstateMatterId);

        builder.Property(c => c.TemplateId)
            .HasColumnName(NpgColumn.ChecklistTemplate.TemplateId);

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.Property(c => c.CreatedBy)
            .HasColumnName(NpgColumn.CreatedBy);

        builder.HasMany(c => c.Items)
            .WithOne(c => c.ChecklistInstance)
            .HasForeignKey(c => c.ChecklistInstanceId);
    }
}
