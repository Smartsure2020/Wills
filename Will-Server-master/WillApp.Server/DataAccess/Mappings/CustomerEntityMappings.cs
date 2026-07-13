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
            CountryId = c.CountryId,
            Country = c.CountryOfOrigin.Description,
            MartialStatusId = c.MartialStatusId,
            MaritalStatus = c.MaritalStatus.Description,
            WishesId = c.WishesId,
            Wish = c.Wishes.Description,
            Title = c.Title,
            IDNumber = c.IDNumber,
            ContactNumber = c.ContactNumber,
            Occupation = c.Occupation,
            HighestEducation = c.HighestEducation,
            MonthlyIncome = c.MonthlyIncome,
            IsSmoker = c.IsSmoker,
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

    public static IQueryable<CustomerDto> MapToDetailedCustomerDto(this IQueryable<Customer> entity)
    {
        return entity.Include(c => c.CustomerRelations)
            .Select(c => new CustomerDto()
            {
                Id = c.Id,
                CountryId = c.CountryId,
                Country = c.CountryOfOrigin.Description,
                MartialStatusId = c.MartialStatusId,
                MaritalStatus = c.MaritalStatus.Description,
                WishesId = c.WishesId,
                Wish = c.Wishes.Description,
                IDNumber = c.IDNumber,
                Broker = c.AssignedTo,
                Title = c.Title,
                ContactNumber = c.ContactNumber,
                Occupation = c.Occupation,
                HighestEducation = c.HighestEducation,
                MonthlyIncome = c.MonthlyIncome,
                IsSmoker = c.IsSmoker,
                RegisteredDonor = c.RegisteredDonor,
                WillDonate = c.WillDonate,
                Active = c.Active,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                //CreatedBy = c.CreatedByAccount.FirstName + " " + c.CreatedByAccount.LastName,
                DateCreated = c.DateCreated,
                DateOfBirth = c.DateOfBirth,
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
            CountryId = entity.CountryId,
            Country = entity.CountryOfOrigin.Description,
            MartialStatusId = entity.MartialStatusId,
            MaritalStatus = entity.MaritalStatus.Description,
            WishesId = entity.WishesId,
            Wish = entity.Wishes.Description,
            ContactNumber = entity.ContactNumber,
            Occupation = entity.Occupation,
            HighestEducation = entity.HighestEducation,
            MonthlyIncome = entity.MonthlyIncome,
            IsSmoker = entity.IsSmoker,
            RegisteredDonor = entity.RegisteredDonor,
            WillDonate = entity.WillDonate,
            Active = entity.Active,
            //CreatedBy = entity.CreatedByAccount.FirstName + " " + entity.CreatedByAccount.LastName,
            DateCreated = entity.DateCreated
        };
    }
}