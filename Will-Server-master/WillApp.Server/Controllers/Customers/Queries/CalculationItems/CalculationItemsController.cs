using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Mappings;
using WillApp.Server.Security;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Customers.Queries.CalculationItems;

[Authorize]
[ApiController]
[Route(RouteProvider.Customer)]
public sealed class CalculationItemsController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public CalculationItemsController(IApplicationDbContext context, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _recordAuthorization = recordAuthorization;
    }

    [HttpGet("calculations")]
    public async Task<IActionResult> Get(int customerId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessCustomerAsync(customerId, cancellationToken))
            return Forbid();

        var calcItems = await _context.CalculationItem
            .Where(c => c.CustomerId == customerId)
            .MapToCalcItem()
            .ToListAsync(cancellationToken);

        CalculationResponse response = new()
        {
            PropertyItems = calcItems.Where(c => c.CalculationItemTypeId == 1).ToList(),
            VehicleItems = calcItems.Where(c => c.CalculationItemTypeId == 2).ToList(),
            InvestmentItems = calcItems.Where(c => c.CalculationItemTypeId == 3).ToList(),
            CreditItems = calcItems.Where(c => c.CalculationItemTypeId == 4).ToList(),
        };

        return Ok(response);
    }
}
