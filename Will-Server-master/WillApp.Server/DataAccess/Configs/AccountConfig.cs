using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class AccountConfig : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable(NpgTable.Account);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id)
            .HasColumnType("CHAR(36)");

        builder.Property(c => c.CustomerId)
            .HasColumnName(NpgColumn.CustomerId);

        builder.Property(c => c.AccountTypeId)
            .HasColumnName(NpgColumn.AccountTypeId);

        builder.Property(c => c.FirstName)
            .HasColumnName(NpgColumn.FirstName);

        builder.Property(c => c.LastName)
            .HasColumnName(NpgColumn.LastName);

        builder.Property(c => c.ContactNumber)
            .HasColumnName(NpgColumn.ContactNumber);

        builder.Property(c => c.Email)
            .HasColumnName(NpgColumn.Email);

        builder.Property(c => c.Active)
            .HasColumnName(NpgColumn.Active);

        builder.Property(c => c.ManageAll)
            .HasColumnName("manage_all");

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.HasOne(c => c.AccountType)
            .WithMany(c => c.Accounts)
            .HasForeignKey(c => c.AccountTypeId);

        builder.HasMany(c => c.AssignedFlowControls)
            .WithOne(c => c.AssignedByAccount);

        builder.HasMany(c => c.CustomersCreated)
            .WithOne(c => c.CreatedByAccount);

        builder.HasMany(c => c.Documents)
            .WithOne(c => c.CreatedByAccount);

        builder.HasMany(c => c.DocumentVersions)
            .WithOne(c => c.CreatedByAccount);

        builder.HasMany(c => c.Flows)
            .WithOne(c => c.Account);

        builder.HasMany(c => c.CreatedFlowControls)
            .WithOne(c => c.CreatedByAccount);

        builder.HasMany(c => c.FlowItems)
            .WithOne(c => c.Checker);

        builder.HasMany(c => c.Relations)
            .WithOne(c => c.CreatedByAccount);
    }
}