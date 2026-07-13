using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Commands.RemoveTemplateItem;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public sealed class RemoveTemplateItemController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public RemoveTemplateItemController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpDelete(EndpointProvider.Document.RemoveTemplateItem)]
    public async Task<IActionResult> Delete([FromQuery] long templateId, CancellationToken cancellationToken)
    {
        var templateItem = await _context.DocumentTemplate
            .Where(c => c.Id == templateId)
            .FirstOrDefaultAsync(cancellationToken);

        _context.DocumentTemplate.Remove(templateItem);

        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Success");
    }
}