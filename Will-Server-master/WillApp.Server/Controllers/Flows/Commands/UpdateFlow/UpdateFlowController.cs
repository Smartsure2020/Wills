using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Flows.Commands.UpdateFlow;

[Authorize]
[ApiController]
[Route(RouteProvider.Flow)]
public sealed class UpdateFlowController : ControllerBase
{
    private readonly IDbCommand<UpdateFlowRequestDto, bool> _updateFlowCommand;

    public UpdateFlowController(IDbCommand<UpdateFlowRequestDto, bool> updateFlowCommand)
    {
        _updateFlowCommand = updateFlowCommand;
    }

    //[HttpPost(EndpointProvider.Flow.UpdateStage)]
    public async Task<IActionResult> Update(UpdateFlowRequest request, CancellationToken cancellationToken)
    {
        UpdateFlowRequestDto requestDto = new(request.FlowId, request.FlowStage);
        Result<bool> result = await _updateFlowCommand.ExecuteAsync(requestDto, cancellationToken);

        return result.IsFailure
            ? ApiResponseHandler.ServerError("Failed to update stage on flow")
            : Ok(result.Value);
    }
}