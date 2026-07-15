using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Security;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Commands.Delete;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public class DeleteDocumentController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public DeleteDocumentController(IApplicationDbContext context, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _recordAuthorization = recordAuthorization;
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete(long documentId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessDocumentAsync(documentId, cancellationToken))
            return Forbid();

        var document = await _context.Document
            .Where(c => c.Id == documentId)
            .FirstOrDefaultAsync(cancellationToken);

        if (document is null) return NotFound();

        document.Active = false;
        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Successfully removed document");
    }
}
