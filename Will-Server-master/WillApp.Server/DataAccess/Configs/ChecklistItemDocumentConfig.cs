using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class ChecklistItemDocumentConfig : IEntityTypeConfiguration<ChecklistItemDocument>
{
    public void Configure(EntityTypeBuilder<ChecklistItemDocument> builder)
    {
        builder.ToTable(NpgTable.ChecklistItemDocument);

        builder.HasKey(c => new { c.ChecklistInstanceItemId, c.DocumentId });

        builder.Property(c => c.ChecklistInstanceItemId)
            .HasColumnName(NpgColumn.ChecklistInstanceItem.ChecklistInstanceItemId);

        builder.Property(c => c.DocumentId)
            .HasColumnName(NpgColumn.DocumentId);

        builder.HasOne(c => c.ChecklistInstanceItem)
            .WithMany(c => c.Documents)
            .HasForeignKey(c => c.ChecklistInstanceItemId);

        builder.HasOne(c => c.Document)
            .WithMany(c => c.ChecklistItemDocuments)
            .HasForeignKey(c => c.DocumentId);
    }
}
