using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Mappings;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Queries.Templates;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public sealed class TemplatesController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public TemplatesController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet(EndpointProvider.Document.Templates)]
    public async Task<IActionResult> Get([FromQuery] TemplatesRequest request, CancellationToken cancellationToken)
    {
        ParentDocumentDto? parentDto = new();
        List<DocumentItemDto> documents = [];

        if (request.ParentId == 0)
        {
            documents = await _context.DocumentTemplate
                .Where(c => c.ParentId == 0)
                .Select(c => new DocumentItemDto()
                {
                    Id = c.Id,
                    DocumentName = c.DocumentName,
                    DateCreated = c.DateCreated,
                })
                .ToListAsync(cancellationToken);

            parentDto.Documents = documents;

            return Ok(parentDto);
        }

        parentDto = await _context.DocumentTemplate
            .Where(c => c.Id == request.ParentId)
            .Select(c => new ParentDocumentDto
            {
                ParentId = c.Id,
                Parent = c.DocumentName
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (parentDto is null) return Problem("Failed");

        documents = await _context.DocumentTemplate
            .Where(c => c.ParentId == request.ParentId)
            .OrderBy(c => c.DocumentName)
            .Select(c => new DocumentItemDto()
            {
                Id = c.Id,
                DocumentName = c.DocumentName,
                DateCreated = c.DateCreated,
            })
            .ToListAsync(cancellationToken);

        parentDto.Documents = documents;

        return Ok(parentDto);
    }
}