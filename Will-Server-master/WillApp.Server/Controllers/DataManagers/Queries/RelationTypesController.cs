using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Enums;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.DataManagers.Queries.AllRelationTypes;

[Authorize]
[ApiController]
[Route(RouteProvider.Data)]
public sealed class RelationTypesController : ControllerBase
{
    private readonly IDbQuery<DropdownEnum, List<DropdownBase>> _getDropdownQuery;

    public RelationTypesController(IDbQuery<DropdownEnum, List<DropdownBase>> getDropdownQuery)
    {
        _getDropdownQuery = getDropdownQuery;
    }

    [OutputCache(PolicyName = "MainCache")]
    [HttpGet(EndpointProvider.Data.RelationTypes)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _getDropdownQuery.GetAsync(DropdownEnum.RelationType, cancellationToken);

        return result.IsFailure
            ? ApiResponseHandler.ServerError("Unable to relation types")
            : Ok(result.Value);
    }
}