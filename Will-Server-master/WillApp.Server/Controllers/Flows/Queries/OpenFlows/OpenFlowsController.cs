using Microsoft.AspNetCore.Mvc;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Flows.Queries.OpenFlows;

[Authorize]
[ApiController]
[Route(RouteProvider.Flow)]
public sealed class OpenFlowsController : ControllerBase
{
    private readonly IDbQuery<OpenFlowRequest, List<FlowItemDto>> _getOpenFlowsQuery;

    public OpenFlowsController(IDbQuery<OpenFlowRequest, List<FlowItemDto>> getOpenFlowsQuery)
    {
        _getOpenFlowsQuery = getOpenFlowsQuery;
    }

    //[HttpGet(EndpointProvider.Flow.OpenFlows)]
    public async Task<IActionResult> Get([FromQuery] OpenFlowRequest request, CancellationToken cancellationToken)
    {
        Result<List<FlowItemDto>> result = await _getOpenFlowsQuery.GetAsync(request, cancellationToken);

        return result.IsFailure
            ? ApiResponseHandler.ServerError("Failed to upload")
            : Ok(result.Value);
    }
}