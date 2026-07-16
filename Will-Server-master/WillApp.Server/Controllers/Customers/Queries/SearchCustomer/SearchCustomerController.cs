using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Extensions;
using WillApp.Server.DataAccess.Mappings;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.Customers.Queries;

[Authorize]
[ApiController]
[Route(RouteProvider.Customer)]
public sealed class SearchCustomerController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public SearchCustomerController(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(string searchText, CancellationToken cancellationToken)
    {
        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return Forbid();

        var manageAll = await _context.Account
            .Where(c => c.Id == accountId && c.Active)
            .Select(c => c.ManageAll)
            .FirstOrDefaultAsync(cancellationToken);

        var customer = await _context.Customer
            .Where(c => c.Active == true)
            .FilterByAdmin(manageAll, accountId)
            .FilterBySearchText(searchText)
            .MapToDetailedCustomerDto()
            .ToListAsync(cancellationToken);

        return Ok(customer);
    }
}
