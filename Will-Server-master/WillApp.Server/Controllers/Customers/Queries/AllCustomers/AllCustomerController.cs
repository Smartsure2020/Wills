using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.Customers.Queries.AllCustomers;

[Authorize]
[ApiController]
[Route(RouteProvider.Customer)]
public sealed class AllCustomerController : ControllerBase
{
    private readonly IDbQuery<CustomerSearchRequest, PaginatedList<CustomerListItemDto>> _getCustomersQuery;

    public AllCustomerController(IDbQuery<CustomerSearchRequest, PaginatedList<CustomerListItemDto>> getCustomersQuery)
    {
        _getCustomersQuery = getCustomersQuery;
    }

    [HttpGet(EndpointProvider.Customer.AdvancedSearch)]
    public async Task<IActionResult> All([FromQuery] AllCustomersRequest request, CancellationToken cancellationToken)
    {
        CustomerSearchRequest customerSearchRequest = new(request.CountryId,
            request.MaritalStatusId,
            request.WishesId,
            request.IncomeMin,
            request.IncomeMax,
            request.SearchText,
            request.IsSmoker,
            request.PageNumber,
            request.QtyPerPage);

        Result<PaginatedList<CustomerListItemDto>> customersPagedResult =
            await _getCustomersQuery.GetAsync(customerSearchRequest, cancellationToken);

        return customersPagedResult.IsFailure
            ? ApiResponseHandler.ServerError("Failed to fetch requested customers")
            : Ok(customersPagedResult.Value);
    }
}