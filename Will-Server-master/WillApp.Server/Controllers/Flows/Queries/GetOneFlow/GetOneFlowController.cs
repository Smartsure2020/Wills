using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.Security;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Flows.Queries.GetOneFlow;

[Authorize]
[ApiController]
[Route(RouteProvider.Flow)]
public sealed class GetOneFlowController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public GetOneFlowController(IApplicationDbContext context, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _recordAuthorization = recordAuthorization;
    }

    [HttpGet(EndpointProvider.Flow.OneFlow)]
    public async Task<IActionResult> GetOneFlow(int flowId, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessFlowControlAsync(flowId, cancellationToken))
            return Forbid();

        var openFlow = await _context.FlowControl.AsSplitQuery()
            .Where(c => c.Id == flowId)
            .Include(c => c.FlowItems)
            .Select(c => new FlowResponse()
            {
                Id = c.Id,
                CustomerId = c.CustomerId,
                Customer = c.Customer.FirstName + " " + c.Customer.LastName,
                FlowTypeId = c.FlowTypeId,
                FlowType = c.FlowType.Description,
                AssignedTo = c.AssignedByAccount.FirstName + " " + c.AssignedByAccount.LastName,
                CreatedBy = c.CreatedByAccount.FirstName + " " + c.CreatedByAccount.LastName,
                DateCreated = c.DateCreated,
                Items = c.FlowItems.Select(x => new FlowItemResponse()
                {
                    Id = x.Id,
                    FlowControlId = x.FlowControlId,
                    FlowControlItemId = x.FlowControlItemId,
                    ControlItemLabel = x.FlowControlItem.Abbreviation,
                    ControlItemDescription = x.FlowControlItem.Description,
                    Applicable = x.Applicable,
                    CheckedDate = x.CheckedDate,
                    CheckedBy = x.CheckedBy,
                    Checker = x.CheckedBy != null ? x.Checker.FirstName + " " + x.Checker.LastName : string.Empty,
                    OrderBy = x.OrderBy,
                    Documents = x.FlowItemDocuments.Where(d => d.Document.IsFolder == false)
                        .Select(d => new FlowItemDocumentResponse()
                        {
                            FlowItemId = x.Id,
                            DocumentId = d.DocumentId,
                            ParentId = d.Document.ParentId,
                            DocumentName = d.Document.DocumentName,
                            IsFolder = d.Document.IsFolder
                        }).ToList()
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        return Ok(openFlow);
    }
}
