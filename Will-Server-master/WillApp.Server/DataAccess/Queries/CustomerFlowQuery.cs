using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Errors;
using WillApp.Server.DataAccess.Mappings;

namespace WillApp.Server.DataAccess.Queries;

public sealed class CustomerFlowQuery : IDbQuery<int, FlowItemDto>
{
    private readonly IApplicationDbContext _context;

    public CustomerFlowQuery(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<FlowItemDto>> GetAsync(int customerId, CancellationToken cancellationToken)
    {
        FlowItemDto? flowItemDto = await _context.Flow
            .Where(c => c.CustomerId == customerId)
            .OrderByDescending(c => c.DateCreated)
            .MapToFlowDto()
            .FirstOrDefaultAsync(cancellationToken);

        if (flowItemDto is null) return Result.Failure<FlowItemDto>(DomainErrors.EntityNotFound);

        return flowItemDto;
    }
}