using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Mappings;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Customers.Queries;

[Authorize]
[ApiController]
[Route(RouteProvider.Customer)]
public sealed class SearchCustomerController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public SearchCustomerController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(string searchText, CancellationToken cancellationToken)
    {
        var upperCaseSearch = searchText.ToUpper();

        var customer = await _context.Customer
            .Where(c => c.Active == true
                        && (c.Email.ToUpper().Contains(upperCaseSearch) || c.FirstName.ToUpper().Contains(searchText) ||
                            c.LastName.ToUpper().Contains(upperCaseSearch)))
            .MapToDetailedCustomerDto()
            .ToListAsync(cancellationToken);

        return Ok(customer);
    }
}