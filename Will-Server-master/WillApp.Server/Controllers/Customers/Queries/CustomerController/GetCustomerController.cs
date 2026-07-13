using Microsoft.AspNetCore.Mvc;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Customers.Queries.CustomerController;

[Authorize]
[ApiController]
[Route(RouteProvider.Customer)]
public class GetCustomerController : ControllerBase
{
    private readonly IDbQuery<int, CustomerDto> _getCustomerQuery;

    public GetCustomerController(IDbQuery<int, CustomerDto> getCustomerQuery)
    {
        _getCustomerQuery = getCustomerQuery;
    }

    [HttpGet(EndpointProvider.Customer.Get)]
    public async Task<IActionResult> Get(int customerId, CancellationToken cancellationToken)
    {
        Result<CustomerDto> customerResult = await _getCustomerQuery.GetAsync(customerId, cancellationToken);

        return customerResult.IsFailure
            ? ApiResponseHandler.ServerError("An error occurred while fetching customer")
            : Ok(customerResult.Value);
    }
}