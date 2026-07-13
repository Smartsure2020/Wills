using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ojave.Core.Extensions.Iterable;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Extensions;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.Flows.Queries.GetFlows;

[Authorize]
[ApiController]
[Route(RouteProvider.Flow)]
public sealed class GetFlowsController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetFlowsController(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    [HttpGet(EndpointProvider.Flow.OpenFlows)]
    public async Task<IActionResult> GetFlows([FromQuery] OpenFlowRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.AccountId;

        var manageAllAccount = await _context.Account
            .Where(c => c.Id == userId)
            .Select(c => c.ManageAll)
            .FirstOrDefaultAsync(cancellationToken);

        var openFlows = await _context.FlowControl
            .FilterByAdmin(manageAllAccount, userId)
            .FilterByFlowTypes(request.FlowTypeId)
            .Where(c => !c.Completed)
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
                    OrderBy = x.OrderBy
                }).ToList()
            })
            .ToPaginatedListAsync(request.PageNumber, request.QtyPerPage);

        return Ok(openFlows);
    }
}