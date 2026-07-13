using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;

namespace WillApp.Server.Controllers.Customers.Commands.AddCustomer;

public static class AddCustomerRequestMapping
{
    public static CustomerAddDto MapToDto(this CustomerAddRequest dto, string createdById)
        => new()
        {
            AssignedTo = dto.AssignedTo,
            CountryId = dto.CountryId,
            MartialStatusId = dto.MartialStatusId,
            WishesId = dto.WishesId,
            Email = dto.Email,
            Title = dto.Title,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            ContactNumber = dto.ContactNumber,
            Occupation = dto.Occupation,
            IDNumber = dto.IDNumber,
            HighestEducation = dto.HighestEducation,
            MonthlyIncome = dto.MonthlyIncome,
            IsSmoker = dto.IsSmoker,
            RegisteredDonor = dto.RegisteredDonor,
            WillDonate = dto.WillDonate,
            DateCreated = DateTime.Now,
            DateOfBirth = dto.DateOfBirth,
            CreatedById = createdById,
            Active = true,
            Relations = dto.Relations.Select(c => new RelationDto()
            {
                RelationTypeId = c.RelationTypeId,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                ContactNumber = c.ContactNumber,
                Title = c.Title,
            }).ToList()
        };
}