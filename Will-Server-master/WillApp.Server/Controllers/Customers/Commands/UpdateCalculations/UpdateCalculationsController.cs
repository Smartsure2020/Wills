using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Customers.Commands.UpdateCalculations;

[Authorize]
[ApiController]
[Route(RouteProvider.Customer)]
public sealed class UpdateCalculationsController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public UpdateCalculationsController(IApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("addcalculations")]
    public async Task<IActionResult> Update(List<CalculationItemDto> calculationItems, CancellationToken cancellationToken)
    {
        var existingItems = calculationItems.Where(c => c.Id != 0).Select(c => c.Id).ToList();
        var newItems = calculationItems.Where(c => c.Id == 0).ToList();

        var items = await _context.CalculationItem
            .Where(c => existingItems.Contains(c.Id))
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            var calc = calculationItems.Where(c => c.Id == item.Id).FirstOrDefault();

            item.Description = calc.Description;
            item.Value = calc.Value ?? 0m;
        }

        foreach (var item in newItems)
        {
            _context.CalculationItem.Add(new CalculationItem()
            {
                CustomerId = item.CustomerId,
                CalculationItemTypeId = item.CalculationItemTypeId,
                Description = item.Description,
                Value = item.Value ?? 0m
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Ok("Successfully added");
    }
}