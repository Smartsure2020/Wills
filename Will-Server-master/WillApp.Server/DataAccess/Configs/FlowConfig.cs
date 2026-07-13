using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class FlowConfig : IEntityTypeConfiguration<Flow>
{
    public void Configure(EntityTypeBuilder<Flow> builder)
    {
        builder.ToTable(NpgTable.Flow);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.FlowTypeId)
            .HasColumnName(NpgColumn.FlowTypeId);

        builder.Property(c => c.CustomerId)
            .HasColumnName(NpgColumn.CustomerId);

        builder.Property(c => c.ClientConfirmId)
            .HasColumnName(NpgColumn.Flow.ClientConfirmId);

        builder.Property(c => c.ClientConfirmDate)
            .HasColumnName(NpgColumn.Flow.ClientConfirmDate);

        builder.Property(c => c.ReceivedId)
            .HasColumnName(NpgColumn.Flow.ReceivedId);

        builder.Property(c => c.ReceivedDate)
            .HasColumnName(NpgColumn.Flow.ReceivedDate);

        builder.Property(c => c.DraftSentId)
            .HasColumnName(NpgColumn.Flow.DraftSentId);

        builder.Property(c => c.DraftSentDate)
            .HasColumnName(NpgColumn.Flow.DraftSentDate);

        builder.Property(c => c.DraftConfirmId)
            .HasColumnName(NpgColumn.Flow.DraftConfirmId);

        builder.Property(c => c.DraftConfirmDate)
            .HasColumnName(NpgColumn.Flow.DraftConfirmDate);

        builder.Property(c => c.FinalSentId)
            .HasColumnName(NpgColumn.Flow.FinalSentId);

        builder.Property(c => c.FinalSentDate)
            .HasColumnName(NpgColumn.Flow.FinalSentDate);

        builder.Property(c => c.FinalConfirmId)
            .HasColumnName(NpgColumn.Flow.FinalConfirmId);

        builder.Property(c => c.FinalConfirmDate)
            .HasColumnName(NpgColumn.Flow.FinalConfirmDate);

        builder.Property(c => c.SignedId)
            .HasColumnName(NpgColumn.Flow.SignedId);

        builder.Property(c => c.SignedDate)
            .HasColumnName(NpgColumn.Flow.SignedDate);

        builder.Property(c => c.VerifiedId)
            .HasColumnName(NpgColumn.Flow.VerifiedId);

        builder.Property(c => c.VerifiedDate)
            .HasColumnName(NpgColumn.Flow.VerifiedDate);

        builder.Property(c => c.FinalVerifiedId)
            .HasColumnName(NpgColumn.Flow.FinalVerifiedId);

        builder.Property(c => c.FinalVerifiedDate)
            .HasColumnName(NpgColumn.Flow.FinalVerifiedDate);

        builder.Property(c => c.CreatedBy)
            .HasColumnName(NpgColumn.CreatedBy);

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.HasOne(c => c.Account)
            .WithMany(c => c.Flows)
            .HasForeignKey(c => c.CreatedBy);

        builder.HasOne(c => c.Customer)
            .WithMany(c => c.Flows)
            .HasForeignKey(c => c.CustomerId);

        builder.HasOne(c => c.FlowType)
            .WithMany(c => c.Flows)
            .HasForeignKey(c => c.FlowTypeId);

    }
}