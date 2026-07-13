using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ojave.Core.Extensions.Iterable;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Extensions;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Accounts.Queries.GetBrokers;

[Authorize]
[ApiController]
[Route(RouteProvider.Account)]
public sealed class GetBrokersController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public GetBrokersController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet(EndpointProvider.Account.GetList)]
    public async Task<IActionResult> GetList([FromQuery] BrokerRequest request, CancellationToken cancellationToken)
    {
        var accounts = await _context.Account
                .Where(c => c.AccountTypeId == request.AccountTypeId
                        && c.Active == true)
                .FilterBySearchText(request.SearchText)
                .Select(c => new AccountDto()
                {
                    AccountId = c.Id,
                    AccountTypeId = c.AccountTypeId,
                    AccountType = c.AccountType.Description,
                    Email = c.Email,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    ContactNumber = c.ContactNumber,
                    ManageAll = c.ManageAll
                })
                .OrderBy(c => c.FirstName)
                .ToPaginatedListAsync(request.PageNumber, request.QtyPerPage);

        return Ok(accounts);
    }
}