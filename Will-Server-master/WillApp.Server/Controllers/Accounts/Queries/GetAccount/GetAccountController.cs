using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.Accounts.Queries.GetAccount;

[Authorize]
[ApiController]
[Route(RouteProvider.Account)]
public sealed class GetAccountController : ControllerBase
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IApplicationDbContext _context;

    public GetAccountController(ICurrentUserService currentUserService, IApplicationDbContext context)
    {
        _currentUserService = currentUserService;
        _context = context;
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrentAccount(CancellationToken cancellationToken)
    {
        var account = await _context.Account
            .Where(c => c.Id == _currentUserService.AccountId)
            .Select(c => new AccountDto()
            {
                AccountId = c.Id,
                AccountTypeId = c.AccountTypeId,
                CustomerId = c.CustomerId ?? 0,
                AccountType = c.AccountType.Description,
                Email = c.Email,
                FirstName = c.FirstName,
                LastName = c.LastName,
                ContactNumber = c.ContactNumber,
                ManageAll = c.ManageAll
            })
            .FirstOrDefaultAsync(cancellationToken);

        return account is null ? Problem("Account not found", null, 500) : Ok(account);
    }
}