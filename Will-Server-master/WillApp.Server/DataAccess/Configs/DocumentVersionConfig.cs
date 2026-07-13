using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;


internal sealed class DocumentVersionConfig : IEntityTypeConfiguration<DocumentVersion>
{
    public void Configure(EntityTypeBuilder<DocumentVersion> builder)
    {
        builder.ToTable(NpgTable.DocumentVersion);

        builder.HasKey(c => c.VersionId);

        builder.Property(c => c.VersionId)
            .HasColumnName(NpgColumn.VersionId);

        builder.Property(c => c.DocumentId)
            .HasColumnName(NpgColumn.DocumentId);

        builder.Property(c => c.VersionNumber)
            .HasColumnName(NpgColumn.VersionNumber);

        builder.Property(c => c.FilePath)
            .HasColumnName(NpgColumn.FilePath);

        builder.Property(c => c.CreatedBy)
            .HasColumnName(NpgColumn.CreatedBy);

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.HasOne(c => c.Document)
            .WithMany(c => c.Versions)
            .HasForeignKey(c => c.DocumentId);

        builder.HasOne(c => c.CreatedByAccount)
            .WithMany(c => c.DocumentVersions)
            .HasForeignKey(c => c.CreatedBy);
    }
}