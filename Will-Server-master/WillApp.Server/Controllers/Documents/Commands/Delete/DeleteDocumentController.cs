using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Commands.Delete;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public class DeleteDocumentController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public DeleteDocumentController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete(long documentId, CancellationToken cancellationToken)
    {
        var document = await _context.Document
            .Where(c => c.Id == documentId)
            .FirstOrDefaultAsync(cancellationToken);

        if (document is null) return Problem("Failed to find document", null, 500);

        document.Active = false;
        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Successfully removed document");
    }
}