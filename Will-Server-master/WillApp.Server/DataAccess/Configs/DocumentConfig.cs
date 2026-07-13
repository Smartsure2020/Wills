using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class DocumentConfig : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable(NpgTable.Document);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.ParentId)
            .HasColumnName(NpgColumn.ParentId);

        builder.Property(c => c.CustomerId)
            .HasColumnName(NpgColumn.CustomerId);

        builder.Property(c => c.DocumentName)
            .HasColumnName(NpgColumn.DocumentName);

        builder.Property(c => c.InternalName)
            .HasColumnName("internal_name");

        builder.Property(c => c.IsFolder)
            .HasColumnName(NpgColumn.IsFolder);

        builder.Property(c => c.InVault)
            .HasColumnName("in_vault");

        builder.Property(c => c.ContentType)
            .HasColumnName(NpgColumn.ContentType);

        builder.Property(c => c.Password)
            .HasColumnName("password");

        builder.Property(c => c.Path)
            .HasColumnName(NpgColumn.FilePath);

        builder.Property(c => c.CreatedBy)
            .HasColumnName(NpgColumn.CreatedBy);

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.Property(c => c.Active)
            .HasColumnName(NpgColumn.Active);

        builder.HasOne(c => c.CreatedByAccount)
            .WithMany(c => c.Documents)
            .HasForeignKey(c => c.CreatedBy);

        builder.HasMany(c => c.Versions)
            .WithOne(c => c.Document);

        builder.HasMany(c => c.Children)
            .WithOne(c => c.Parent)
            .HasForeignKey(c => c.ParentId);

        builder.HasMany(c => c.FlowItemDocuments)
            .WithOne(c => c.Document);
    }
}