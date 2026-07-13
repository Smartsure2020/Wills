using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Extensions;

public static class CustomerFilterQueryables
{
    public static IQueryable<Customer> FilterByAdmin(this IQueryable<Customer> entity, bool manageAll, string userId)
        => entity.Where(c => manageAll == true || c.AssignedTo == userId);

    public static IQueryable<Customer> FilterByMaritalStatus(this IQueryable<Customer> entity, int maritalStatusId)
        => entity.Where(c => maritalStatusId == 0 || c.MartialStatusId == maritalStatusId);

    public static IQueryable<Customer> FilterByCountry(this IQueryable<Customer> entity, int countryId)
        => entity.Where(c => countryId == 0 || c.CountryId == countryId);

    public static IQueryable<Customer> FilterByWishes(this IQueryable<Customer> entity, int wishesId)
        => entity.Where(c => wishesId == 0 || c.WishesId == wishesId);

    public static IQueryable<Customer> FilterBySearchText(this IQueryable<Customer> entity, string searchText)
        => entity.Where(c => string.IsNullOrWhiteSpace(searchText) ||
                             (c.FirstName.ToUpper().Contains(searchText.ToUpper())
                             || c.LastName.ToUpper().Contains(searchText.ToUpper()))
                             || c.Email.ToUpper().Contains(searchText.ToUpper()));

    public static IQueryable<Customer> FilterBySmoker(this IQueryable<Customer> entity, bool? isSmoker)
        => entity.Where(c => isSmoker == null || c.IsSmoker == isSmoker);

    public static IQueryable<Customer> FilterByMinAndMax(this IQueryable<Customer> entity, decimal min, decimal max)
        => entity.Where(c => min == 0m && max == 0m || c.MonthlyIncome >= min && c.MonthlyIncome <= max);
}