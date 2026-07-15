using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Security;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Commands.MoveDocument;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public sealed class MoveDocumentController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public MoveDocumentController(IApplicationDbContext context, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _recordAuthorization = recordAuthorization;
    }

    [HttpPost("Move")]
    public async Task<IActionResult> Move(MoveDocumentRequest request, CancellationToken cancellationToken)
    {
        if (request.ParentId > 0 && !await _recordAuthorization.CanAccessDocumentAsync(request.ParentId, cancellationToken))
            return Forbid();

        foreach (var documentId in request.Documents)
        {
            if (!await _recordAuthorization.CanAccessDocumentAsync(documentId, cancellationToken))
                return Forbid();
        }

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
