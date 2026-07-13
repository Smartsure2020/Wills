using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Mappings;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Queries.FlowItemDocuments;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public sealed class FlowItemDocumentsController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public FlowItemDocumentsController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet(EndpointProvider.Document.FlowItemDocuments)]
    public async Task<IActionResult> Get(int flowItemId, CancellationToken cancellationToken)
    {
        if (flowItemId <= 0) return BadRequest("Invalid request");

        var documentIds = await _context.FlowItemDocument
            .Where(c => c.FlowItemId == flowItemId
                    && c.Document.Active == true)
            .Select(c => c.DocumentId)
            .ToListAsync(cancellationToken);

        var documents = await _context.Document
            .Where(c => documentIds.Contains(c.Id))
            .MapToDocumentDto()
            .ToListAsync(cancellationToken);

        return Ok(documents);
    }
}