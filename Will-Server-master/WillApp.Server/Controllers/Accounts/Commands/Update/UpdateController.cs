using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Security;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.Accounts.Commands.Update;

[Authorize]
[ApiController]
[Route(RouteProvider.Account)]
public sealed class UpdateController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public UpdateController(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _currentUserService = currentUserService;
        _recordAuthorization = recordAuthorization;
    }

    [HttpPost("update")]
    public async Task<IActionResult> Update(UpdateRequest request, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessAccountAsync(request.Id, cancellationToken))
            return Forbid();

        var account = await _context.Account
            .Where(c => c.Id == request.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (account is null) return Problem("Failed to find account", null, 500);

        var manageAll = await _recordAuthorization.CanManageAllAsync(cancellationToken);
        var selfUpdate = string.Equals(_currentUserService.AccountId, request.Id, StringComparison.Ordinal);

        if (!manageAll && (!selfUpdate || request.ManageAll != account.ManageAll))
            return Forbid();

        if (manageAll && account.ManageAll && !request.ManageAll)
        {
            var anotherManageAllExists = await _context.Account
                .AnyAsync(c => c.Id != account.Id && c.Active && c.ManageAll, cancellationToken);

            if (!anotherManageAllExists)
                return BadRequest("At least one active administrator must remain.");
        }

        account.FirstName = request.FirstName;
        account.LastName = request.LastName;
        account.Email = request.Email;
        account.ContactNumber = request.ContactNumber;
        if (manageAll)
            account.ManageAll = request.ManageAll;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Successfully updated");
    }
}
