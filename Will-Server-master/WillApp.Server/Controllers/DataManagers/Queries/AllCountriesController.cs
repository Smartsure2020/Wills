using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.DataManagers.Queries.AllCountries;

[Authorize]
[ApiController]
[Route(RouteProvider.Data)]
public sealed class AllCountriesController : ControllerBase
{
    private readonly IDbQuery<string?, List<DropdownBase>> _getCountriesQuery;

    public AllCountriesController(IDbQuery<string?, List<DropdownBase>> getCountriesQuery)
    {
        _getCountriesQuery = getCountriesQuery;
    }

    [OutputCache(PolicyName = "MainCache")]
    [HttpGet(EndpointProvider.Data.Countries)]
    public async Task<IActionResult> GetCountries(string? searchText, CancellationToken cancellationToken)
    {
        Result<List<DropdownBase>> dropdownResult = await _getCountriesQuery.GetAsync(searchText, cancellationToken);

        return dropdownResult.IsFailure
            ? ApiResponseHandler.ServerError("Unable to fetch countries")
            : Ok(dropdownResult.Value);
    }
}