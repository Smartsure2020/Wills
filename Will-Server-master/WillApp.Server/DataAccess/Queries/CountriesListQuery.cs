using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Mappings;

namespace WillApp.Server.DataAccess.Queries;

public sealed class CountriesListQuery : IDbQuery<string?, List<DropdownBase>>
{
    private readonly IApplicationDbContext _context;

    public CountriesListQuery(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<DropdownBase>>> GetAsync(string? input, CancellationToken cancellationToken)
    {
        List<DropdownBase> countries;

        if (input is null)
        {
            countries = await _context.Country
                .MapToDropdown()
                .ToListAsync(cancellationToken);
        }
        else
        {
            countries = await _context.Country
                .Where(c => c.Description.Contains(input))
                .MapToDropdown()
                .ToListAsync(cancellationToken);
        }

        return Result.Success(countries);
    }
}