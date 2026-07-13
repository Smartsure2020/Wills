using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Npg;

namespace WillApp.Server.DataAccess.Configs;

internal sealed class CustomerConfig : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable(NpgTable.Customer);

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName(NpgColumn.Id);

        builder.Property(c => c.CountryId)
            .HasColumnName(NpgColumn.CountryId);

        builder.Property(c => c.MartialStatusId)
            .HasColumnName(NpgColumn.MartialStatusId);

        builder.Property(c => c.WishesId)
            .HasColumnName(NpgColumn.WishesId);

        builder.Property(c => c.Title)
            .HasColumnName(NpgColumn.Title)
            .HasMaxLength(5);

        builder.Property(c => c.FirstName)
            .HasColumnName(NpgColumn.FirstName);

        builder.Property(c => c.AssignedTo)
            .HasColumnName("assigned_to");

        builder.Property(c => c.LastName)
            .HasColumnName(NpgColumn.LastName);

        builder.Property(c => c.IDNumber)
            .HasColumnName(NpgColumn.IDNumber);

        builder.Property(c => c.ContactNumber)
            .HasColumnName(NpgColumn.ContactNumber);

        builder.Property(c => c.Email)
            .HasColumnName(NpgColumn.Email);

        builder.Property(c => c.Occupation)
            .HasColumnName(NpgColumn.Customer.Occupation);

        builder.Property(c => c.MonthlyIncome)
            .HasColumnName(NpgColumn.Customer.MonthlyIncome);

        builder.Property(c => c.HighestEducation)
            .HasColumnName(NpgColumn.Customer.HighestEducation);

        builder.Property(c => c.IsSmoker)
            .HasColumnName(NpgColumn.Customer.IsSmoker);

        builder.Property(c => c.RegisteredDonor)
            .HasColumnName(NpgColumn.Customer.RegisteredDonor);

        builder.Property(c => c.WillDonate)
            .HasColumnName(NpgColumn.Customer.WillDonate);

        builder.Property(c => c.Active)
            .HasColumnName(NpgColumn.Active);

        builder.Property(c => c.DateOfBirth)
            .HasColumnName(NpgColumn.DateOfBirth);

        builder.Property(c => c.CreatedBy)
            .HasColumnName(NpgColumn.CreatedBy);

        builder.Property(c => c.DateCreated)
            .HasColumnName(NpgColumn.DateCreated);

        builder.HasOne(c => c.CreatedByAccount)
            .WithMany(c => c.CustomersCreated)
            .HasForeignKey(c => c.CreatedBy);

        builder.HasOne(c => c.CountryOfOrigin)
            .WithMany(c => c.Customers)
            .HasForeignKey(c => c.CountryId);

        builder.HasOne(c => c.MaritalStatus)
            .WithMany(c => c.Customers)
            .HasForeignKey(c => c.MartialStatusId);

        builder.HasOne(c => c.Wishes)
            .WithMany(c => c.Customers)
            .HasForeignKey(c => c.WishesId);

        builder.HasMany(c => c.FlowControls)
            .WithOne(c => c.Customer);

        builder.HasMany(c => c.Documents)
            .WithOne(c => c.Customer);

        builder.HasMany(c => c.Flows)
            .WithOne(c => c.Customer);
    }
}