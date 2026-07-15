using Microsoft.AspNetCore.Mvc;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Commands;
using WillApp.Server.Security;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.Flows.Commands.CreateFlowControl;

[Authorize]
[ApiController]
[Route(RouteProvider.Flow)]
public sealed class CreateFlowControlController : ControllerBase
{
    private readonly IDbCommand<CreateFlowRequestDto, bool> _createFlowCommand;
    private readonly ICurrentUserService _currentUserService;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public CreateFlowControlController(ICurrentUserService currentUserService, IDbCommand<CreateFlowRequestDto, bool> createFlowCommand, IRecordAuthorizationService recordAuthorization)
    {
        _createFlowCommand = createFlowCommand;
        _currentUserService = currentUserService;
        _recordAuthorization = recordAuthorization;
    }

    [HttpPost(EndpointProvider.Flow.CreateControl)]
    public async Task<IActionResult> CreateFlow(CreateControlFlowRequest request, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanAccessCustomerAsync(request.CustomerId, cancellationToken))
            return Forbid();

        CreateFlowRequestDto requestDto = new(
            _currentUserService.AccountId,
            request.AssignedTo,
            request.CustomerId,
            request.FlowTypeId);

        Result<bool> result = await _createFlowCommand.ExecuteAsync(requestDto, cancellationToken);

        return result.IsSuccess ? Ok("Create Flow") : Problem("Failed");
    }
}
