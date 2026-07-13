using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Commands.MoveDocument;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public sealed class MoveDocumentController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public MoveDocumentController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("Move")]
    public async Task<IActionResult> Move(MoveDocumentRequest request, CancellationToken cancellationToken)
    {
        var document = await _context.Document
            .Where(c => request.Documents.Contains(c.Id))
            .ToListAsync(cancellationToken);

        foreach (var item in document)
        {
            item.ParentId = request.ParentId;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Move Successfully");
    }
}