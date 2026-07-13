using Microsoft.AspNetCore.Mvc;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Documents.Commands.AddTemplate;

[Authorize]
[ApiController]
[Route(RouteProvider.Document)]
public sealed class AddTemplateItemController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public AddTemplateItemController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost(EndpointProvider.Document.AddTemplateItem)]
    public async Task<IActionResult> AddTemplate(AddTemplateItemRequest request, CancellationToken cancellationToken)
    {
        _context.DocumentTemplate.Add(new DocumentTemplate()
        {
            ParentId = request.ParentId,
            DocumentName = request.FolderName,
            DateCreated = DateTime.Now,
        });

        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Successfully added");
    }
}