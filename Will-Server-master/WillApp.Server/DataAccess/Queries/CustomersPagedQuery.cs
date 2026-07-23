using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using Ojave.Core.Extensions.Iterable;
using Ojave.Core.System;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Extensions;
using WillApp.Server.DataAccess.Mappings;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.DataAccess.Queries;

public sealed class CustomersPagedQuery : IDbQuery<CustomerSearchRequest, PaginatedList<CustomerListItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CustomersPagedQuery(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<PaginatedList<CustomerListItemDto>>> GetAsync(CustomerSearchRequest input, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.AccountId;

        var manageAllAccount = await _context.Account
            .Where(c => c.Id == userId)
            .Select(c => c.ManageAll)
            .FirstOrDefaultAsync(cancellationToken);

        var customerPagedList = await _context.Customer
            .FilterByAdmin(manageAllAccount, userId)
            .FilterBySearchText(input.searchText)
            .FilterByCountry(input.countryId)
            .FilterByMaritalStatus(input.maritalStatusId)
            .FilterByWishes(input.wishesId)
            .FilterBySmoker(input.isSmoker)
            .FilterByMinAndMax(input.monthlyIncomeMin, input.monthlyIncomeMax)
            .MapToCustomerListItemDto()
            .ToPaginatedListAsync(input.pageNumber, input.qtyPerPage);

        return customerPagedList;
    }
}