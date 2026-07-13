using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class DocumentTemplateConfig : IEntityTypeConfiguration<DocumentTemplate>
{
    public void Configure(EntityTypeBuilder<DocumentTemplate> builder)
    {
        builder.ToTable(NpgTable.DocumentTemplate);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.ParentId)
            .HasColumnName(NpgColumn.ParentId);

        builder.Property(c => c.DocumentName)
            .HasColumnName(NpgColumn.DocumentName);

        builder.Property(c => c.IsFolder)
            .HasColumnName(NpgColumn.IsFolder);

        builder.Property(c => c.ContentType)
            .HasColumnName(NpgColumn.ContentType);

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.HasMany(c => c.Children)
            .WithOne(c => c.Parent)
            .HasForeignKey(c => c.ParentId);
    }
}