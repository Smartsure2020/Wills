using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Mappings;

public static class DropdownMappings
{
    public static IQueryable<DropdownBase> MapToDropdown(this IQueryable<Country> entity)
        => entity.Select(c => new DropdownBase()
        {
            Id = c.Id,
            Description = c.Description
        });

    public static IQueryable<DropdownBase> MapToDropdown(this IQueryable<FlowType> entity)
        => entity.Select(c => new DropdownBase()
        {
            Id = c.Id,
            Description = c.Description
        });

    public static IQueryable<DropdownBase> MapToDropdown(this IQueryable<RelationType> entity)
        => entity.Select(c => new DropdownBase()
        {
            Id = c.Id,
            Description = c.Description
        });

    public static IQueryable<DropdownBase> MapToDropdown(this IQueryable<MaritalStatus> entity)
        => entity.Select(c => new DropdownBase()
        {
            Id = c.Id,
            Description = c.Description
        });

    public static IQueryable<DropdownBase> MapToDropdown(this IQueryable<Wishes> entity)
        => entity.Select(c => new DropdownBase()
        {
            Id = c.Id,
            Description = c.Description
        });
}