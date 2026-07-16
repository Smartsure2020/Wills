using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Security;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Commands.RemoveTemplateItem;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public sealed class RemoveTemplateItemController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public RemoveTemplateItemController(IApplicationDbContext context, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _recordAuthorization = recordAuthorization;
    }

    [HttpDelete(EndpointProvider.Document.RemoveTemplateItem)]
    public async Task<IActionResult> Delete([FromQuery] long templateId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanManageAllAsync(cancellationToken))
            return Forbid();

        var templateItem = await _context.DocumentTemplate
            .Where(c => c.Id == templateId)
            .FirstOrDefaultAsync(cancellationToken);

        if (templateItem is null) return NotFound();

        _context.DocumentTemplate.Remove(templateItem);

        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Success");
    }
}
