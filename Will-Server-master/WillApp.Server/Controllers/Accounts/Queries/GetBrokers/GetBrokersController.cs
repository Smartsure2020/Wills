using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ojave.Core.Extensions.Iterable;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Extensions;
using WillApp.Server.Security;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Accounts.Queries.GetBrokers;

[Authorize]
[ApiController]
[Route(RouteProvider.Account)]
public sealed class GetBrokersController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public GetBrokersController(IApplicationDbContext context, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _recordAuthorization = recordAuthorization;
    }

    [HttpGet(EndpointProvider.Account.GetList)]
    public async Task<IActionResult> GetList([FromQuery] BrokerRequest request, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanManageAllAsync(cancellationToken))
            return Forbid();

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
