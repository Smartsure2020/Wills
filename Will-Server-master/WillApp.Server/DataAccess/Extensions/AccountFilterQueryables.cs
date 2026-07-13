using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Extensions;

public static class AccountFilterQueryables
{
    public static IQueryable<Account> FilterBySearchText(this IQueryable<Account> entity, string searchText)
        => entity.Where(c => string.IsNullOrWhiteSpace(searchText) ||
                             (c.FirstName.ToUpper().Contains(searchText.ToUpper())
                              || c.LastName.ToUpper().Contains(searchText.ToUpper()))
                             || c.Email.ToUpper().Contains(searchText.ToUpper()));
}