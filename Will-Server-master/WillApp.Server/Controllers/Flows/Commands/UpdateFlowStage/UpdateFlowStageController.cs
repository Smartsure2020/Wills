using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Security;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.Flows.Commands.UpdateFlowStage;

[Authorize]
[ApiController]
[Route(RouteProvider.Flow)]
public sealed class UpdateFlowStageController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public UpdateFlowStageController(IApplicationDbContext context, ICurrentUserService currentUserService, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _currentUserService = currentUserService;
        _recordAuthorization = recordAuthorization;
    }

    [HttpPost(EndpointProvider.Flow.UpdateStage)]
    public async Task<IActionResult> Update(UpdateFlowRequest request, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessFlowItemAsync(request.Id, cancellationToken))
            return Forbid();

        var flowItem = await _context.FlowItem
                .Where(c => c.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

        if (flowItem is null) return BadRequest("Unable to save");

        if (flowItem.Applicable != request.Applicable)
        {
            flowItem.Applicable = request.Applicable;

            await _context.SaveChangesAsync(cancellationToken);
            return Ok("Success");
        }

        if (flowItem.CheckedDate is not null) return BadRequest("Already checked");

        var LastFlowItem = await _context.FlowItem
            .Where(c => c.FlowControlId == request.FlowControlId)
            .OrderByDescending(c => c.OrderBy)
            .FirstOrDefaultAsync(cancellationToken);

        var flowControl = await _context.FlowControl
            .Where(c => c.Id == request.FlowControlId)
            .FirstOrDefaultAsync(cancellationToken);

        flowItem.CheckedDate = DateTime.Now;
        flowItem.CheckedBy = _currentUserService.AccountId;

        if (LastFlowItem.OrderBy == flowItem.OrderBy)
        {
            flowControl.Completed = true;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Successfully updated the stage");
    }
}
