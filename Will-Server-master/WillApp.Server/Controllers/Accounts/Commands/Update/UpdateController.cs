using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Accounts.Commands.Update;

[Authorize]
[ApiController]
[Route(RouteProvider.Account)]
public sealed class UpdateController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public UpdateController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("update")]
    public async Task<IActionResult> Update(UpdateRequest request, CancellationToken cancellationToken)
    {
        var account = await _context.Account
            .Where(c => c.Id == request.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (account is null) return Problem("Failed to find account", null, 500);

        account.FirstName = request.FirstName;
        account.LastName = request.LastName;
        account.Email = request.Email;
        account.ManageAll = request.ManageAll;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Successfully updated");
    }
}