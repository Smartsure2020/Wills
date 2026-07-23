using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Mappings;

public static class CustomerEntityMappings
{
    public static IQueryable<CustomerDto> MapToCustomerDto(this IQueryable<Customer> entity)
    {
        return entity.Include(c => c.CustomerRelations)
            .Select(c => new CustomerDto()
        {
            Id = c.Id,
            CountryId = c.CountryId ?? 0,
            Country = c.CountryOfOrigin != null ? c.CountryOfOrigin.Description : string.Empty,
            MartialStatusId = c.MartialStatusId ?? 0,
            MaritalStatus = c.MaritalStatus != null ? c.MaritalStatus.Description : string.Empty,
            WishesId = c.WishesId ?? 0,
            Wish = c.Wishes != null ? c.Wishes.Description : string.Empty,
            Title = c.Title,
            IDNumber = c.IDNumber,
            ContactNumber = c.ContactNumber,
            Occupation = c.Occupation,
            HighestEducation = c.HighestEducation,
            MonthlyIncome = c.MonthlyIncome,
            IsSmoker = c.IsSmoker ?? false,
            RegisteredDonor = c.RegisteredDonor,
            WillDonate = c.WillDonate,
            Active = c.Active,
            FirstName = c.FirstName,
            LastName = c.LastName,
            Broker = c.AssignedTo,
            Email = c.Email,
            CreatedBy = c.CreatedByAccount.FirstName + " " + c.CreatedByAccount.LastName,
            DateOfBirth = c.DateOfBirth,
            DateCreated = c.DateCreated,
        });
    }

    public static IQueryable<CustomerListItemDto> MapToCustomerListItemDto(this IQueryable<Customer> entity)
    {
        return entity.Select(c => new CustomerListItemDto()
        {
            Id = c.Id,
            FirstName = c.FirstName,
            LastName = c.LastName,
            Broker = c.AssignedTo,
            Country = c.CountryOfOrigin != null ? c.CountryOfOrigin.Description : string.Empty,
            IntakeStatus = c.IntakeStatus,
            DateCreated = c.DateCreated
        });
    }

    public static IQueryable<CustomerDto> MapToDetailedCustomerDto(this IQueryable<Customer> entity)
    {
        return entity.Include(c => c.CustomerRelations)
            .Select(c => new CustomerDto()
            {
                Id = c.Id,
                CountryId = c.CountryId ?? 0,
                Country = c.CountryOfOrigin != null ? c.CountryOfOrigin.Description : string.Empty,
                MartialStatusId = c.MartialStatusId ?? 0,
                MaritalStatus = c.MaritalStatus != null ? c.MaritalStatus.Description : string.Empty,
                WishesId = c.WishesId ?? 0,
                Wish = c.Wishes != null ? c.Wishes.Description : string.Empty,
                IDNumber = c.IDNumber,
                Broker = c.AssignedTo,
                Title = c.Title,
                ContactNumber = c.ContactNumber,
                Occupation = c.Occupation,
                HighestEducation = c.HighestEducation,
                MonthlyIncome = c.MonthlyIncome,
                IsSmoker = c.IsSmoker ?? false,
                RegisteredDonor = c.RegisteredDonor,
                WillDonate = c.WillDonate,
                Active = c.Active,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                //CreatedBy = c.CreatedByAccount.FirstName + " " + c.CreatedByAccount.LastName,
                DateCreated = c.DateCreated,
                DateOfBirth = c.DateOfBirth,
                IntakeStatus = c.IntakeStatus,
                Relations = c.CustomerRelations
                    .Select(r => new RelationDto()
                    {
                        Id = r.RelationId,
                        RelationTypeId = r.Relation.RelationTypeId,
                        RelationType = r.Relation.RelationType.Description,
                        Title = r.Relation.Title,
                        FirstName = r.Relation.FirstName,
                        LastName = r.Relation.LastName,
                        Email = r.Relation.Email,
                        ContactNumber = r.Relation.ContactNumber,
                    }).ToList()
            });
    }

    public static CustomerDto MapToCustomerDto(this Customer entity)
    {
        return new CustomerDto()
        {
            Id = entity.Id,
            CountryId = entity.CountryId ?? 0,
            Country = entity.CountryOfOrigin?.Description ?? string.Empty,
            MartialStatusId = entity.MartialStatusId ?? 0,
            MaritalStatus = entity.MaritalStatus?.Description ?? string.Empty,
            WishesId = entity.WishesId ?? 0,
            Wish = entity.Wishes != null ? entity.Wishes.Description : string.Empty,
            ContactNumber = entity.ContactNumber,
            Occupation = entity.Occupation,
            HighestEducation = entity.HighestEducation,
            MonthlyIncome = entity.MonthlyIncome,
            IsSmoker = entity.IsSmoker ?? false,
            RegisteredDonor = entity.RegisteredDonor,
            WillDonate = entity.WillDonate,
            Active = entity.Active,
            //CreatedBy = entity.CreatedByAccount.FirstName + " " + entity.CreatedByAccount.LastName,
            DateCreated = entity.DateCreated
        };
    }
}