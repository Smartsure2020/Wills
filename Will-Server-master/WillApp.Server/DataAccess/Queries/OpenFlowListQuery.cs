using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Extensions;
using WillApp.Server.DataAccess.Mappings;

namespace WillApp.Server.DataAccess.Queries;

public sealed class OpenFlowListQuery : IDbQuery<OpenFlowRequest, List<FlowItemDto>>
{
    private readonly IApplicationDbContext _context;

    public OpenFlowListQuery(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<FlowItemDto>>> GetAsync(OpenFlowRequest input, CancellationToken cancellationToken)
    {
        List<FlowItemDto> flows = await _context.Flow
            .Where(c => c.FinalVerifiedDate == null)
            .FilterByFlowType(input.FlowTypeId)
            .FilterByCustomer(input.SearchText)
            .FilterByStage(input.Stage)
            .OrderByDescending(c => c.DateCreated)
            .MapToFlowDto()
            .ToListAsync(cancellationToken);

        flows = flows.DistinctBy(c => c.CustomerId).ToList();

        return flows;
    }
}