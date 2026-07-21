using Microsoft.AspNetCore.Mvc;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Contexts;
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
    private readonly IApplicationDbContext _context;

    public AddCustomerController(IDbCommand<CustomerAddDto, CustomerDto> addCustomerCommand, ICurrentUserService currentUserService, IApplicationDbContext context)
    {
        _addCustomerCommand = addCustomerCommand;
        _currentUserService = currentUserService;
        _context = context;
    }

    [HttpPost(EndpointProvider.Customer.Add)]
    public async Task<IActionResult> Add(CustomerAddRequest request, CancellationToken cancellationToken)
    {
        if (!await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(_context.Country, c => c.Id == request.CountryId, cancellationToken)
            || !await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(_context.MartialStatus, c => c.Id == request.MartialStatusId, cancellationToken)
            || !await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(_context.Wishes, c => c.Id == request.WishesId, cancellationToken))
        {
            return ApiResponseHandler.BadRequest("One or more lookup values are not configured for this environment");
        }

        var relationTypeIds = request.Relations
            .Where(r => !string.IsNullOrWhiteSpace(r.FirstName) || !string.IsNullOrWhiteSpace(r.LastName))
            .Select(r => r.RelationTypeId)
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (relationTypeIds.Count > 0)
        {
            var knownCount = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
                .CountAsync(_context.RelationType, rt => relationTypeIds.Contains(rt.Id), cancellationToken);

            if (knownCount != relationTypeIds.Count)
            {
                return ApiResponseHandler.BadRequest("One or more family-member relationship types are not configured for this environment");
            }
        }

        CustomerAddDto customerAddDto = request.MapToDto(_currentUserService.AccountId);
        Result<CustomerDto> result = await _addCustomerCommand.ExecuteAsync(customerAddDto, cancellationToken);

        if (!result.IsFailure)
        {
            return Ok(result.Value.Id);
        }

        return ApiResponseHandler.ServerError("Unable to create customer. Please retry using the request ID if the problem continues.", HttpContext.TraceIdentifier);
    }
}
