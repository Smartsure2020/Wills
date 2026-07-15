using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Security;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Customers.Commands.Assign;

[Authorize]
[ApiController]
[Route(RouteProvider.Customer)]
public sealed class AssignController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public AssignController(IApplicationDbContext context, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _recordAuthorization = recordAuthorization;
    }

    [HttpPost(EndpointProvider.Customer.AssignBroker)]
    public async Task<IActionResult> Assign(AssignRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserId)) return BadRequest("Invalid user");

        if (!await _recordAuthorization.CanManageAllAsync(cancellationToken))
            return Forbid();

        var customer = await _context.Customer
            .Where(c => c.Id == request.CustomerId)
            .FirstOrDefaultAsync(cancellationToken);

        if (customer is null) return BadRequest("Invalid request");

        customer.AssignedTo = request.UserId;

       var flows = await _context.FlowControl
           .Where(c => c.CustomerId == request.CustomerId)
           .ToListAsync(cancellationToken);

       foreach (var item in flows)
       {
           item.AssignedTo = request.UserId;
       }

       await _context.SaveChangesAsync(cancellationToken);

       return Ok("Successfully assigned");
    }
}
