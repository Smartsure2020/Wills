using Microsoft.AspNetCore.Mvc;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.Customers.Commands.AddCustomer;

[Authorize]
[ApiController]
[Route(RouteProvider.Customer)]
public sealed class AddCustomerController : ControllerBase
{
    private readonly IDbCommand<CustomerAddDto, CustomerDto> _addCustomerCommand;
    private readonly ICurrentUserService _currentUserService;

    public AddCustomerController(IDbCommand<CustomerAddDto, CustomerDto> addCustomerCommand, ICurrentUserService currentUserService)
    {
        _addCustomerCommand = addCustomerCommand;
        _currentUserService = currentUserService;
    }

    [HttpPost(EndpointProvider.Customer.Add)]
    public async Task<IActionResult> Add(CustomerAddRequest request, CancellationToken cancellationToken)
    {
        CustomerAddDto customerAddDto = request.MapToDto(_currentUserService.AccountId);
        Result<CustomerDto> result = await _addCustomerCommand.ExecuteAsync(customerAddDto, cancellationToken);

        return result.IsFailure
            ? ApiResponseHandler.ServerError("Failed to add new customer")
            : Ok(result.Value.Id);
    }
}