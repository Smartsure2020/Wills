using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class FlowControlItemDocumentConfig : IEntityTypeConfiguration<FlowItemDocument>
{
    public void Configure(EntityTypeBuilder<FlowItemDocument> builder)
    {
        builder.ToTable(NpgTable.FlowItemDocument);

        builder.HasKey(c => new { c.DocumentId, FlowControlItemId = c.FlowItemId });

        builder.Property(c => c.DocumentId)
            .HasColumnName(NpgColumn.DocumentId);

        builder.Property(c => c.FlowItemId)
            .HasColumnName(NpgColumn.FlowItemId);

        builder.HasOne(c => c.Document)
            .WithMany(c => c.FlowItemDocuments)
            .HasForeignKey(c => c.DocumentId);

        builder.HasOne(c => c.FlowItem)
            .WithMany(c => c.FlowItemDocuments)
            .HasForeignKey(c => c.FlowItemId);
    }
}