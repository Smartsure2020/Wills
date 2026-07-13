using Ojave.Core.Extensions;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Mappings;

public static class CalculationMappings
{
    public static IQueryable<CalculationItemDto> MapToCalcItem(this IQueryable<CalculationItem> entity)
        => entity.Select(c => new CalculationItemDto
        {
            Id = c.Id,
            CustomerId = c.CustomerId,
            CalculationItemTypeId = c.CalculationItemTypeId,
            CalculationItemType = c.CalculationItemType.Description,
            Description = c.Description,
            Value = c.Value.PrecisionExpression()
        });
}