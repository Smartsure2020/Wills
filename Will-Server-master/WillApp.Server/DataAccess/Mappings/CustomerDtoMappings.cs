using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Mappings;

public static class CustomerDtoMappings
{
    public static Customer MapToCustomer(this CustomerAddDto dto)
        => new Customer()
        {
            AssignedTo = dto.AssignedTo,
            CountryId = dto.CountryId,
            MartialStatusId = dto.MartialStatusId,
            WishesId = dto.WishesId,
            Email = dto.Email,
            Title = dto.Title,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            IDNumber = dto.IDNumber,
            ContactNumber = dto.ContactNumber,
            Occupation = dto.Occupation,
            HighestEducation = dto.HighestEducation,
            MonthlyIncome = dto.MonthlyIncome,
            IsSmoker = dto.IsSmoker,
            RegisteredDonor = dto.RegisteredDonor,
            WillDonate = dto.WillDonate,
            CreatedBy = dto.CreatedById,
            DateOfBirth = dto.DateOfBirth,
            DateCreated = dto.DateCreated,
            Active = true
        };
}