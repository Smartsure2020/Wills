using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Enums;
using WillApp.Server.DataAccess.Mappings;

namespace WillApp.Server.DataAccess.Queries;

public sealed class DropdownListQuery : IDbQuery<DropdownEnum, List<DropdownBase>>
{
    private readonly IApplicationDbContext _context;

    public DropdownListQuery(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<DropdownBase>>> GetAsync(DropdownEnum type, CancellationToken cancellationToken)
    {
        var dropdownList = type switch
        {
            DropdownEnum.FlowType => await _context.FlowType.MapToDropdown().ToListAsync(cancellationToken),
            DropdownEnum.MaritalStatus => await _context.MartialStatus.MapToDropdown().ToListAsync(cancellationToken),
            DropdownEnum.RelationType => await _context.RelationType.MapToDropdown().ToListAsync(cancellationToken),
            DropdownEnum.Wishes => await _context.Wishes.MapToDropdown().ToListAsync(cancellationToken),
        };

        return Result.Success(dropdownList);
    }
}