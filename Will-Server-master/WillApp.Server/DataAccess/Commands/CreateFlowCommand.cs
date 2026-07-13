using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Mappings;
using WillApp.Server.Shared.Errors;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.DataAccess.Commands;

public sealed class CreateFlowCommand : IDbCommand<CreateFlowRequestDto, FlowItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CreateFlowCommand(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<FlowItemDto>> ExecuteAsync(CreateFlowRequestDto input, CancellationToken cancellationToken)
    {
        if (input.FlowTypeId <= 0 || input.CustomerId <= 0)
            return Result.Failure<FlowItemDto>(ValidationError.InvalidIdParam);

        Flow? flowEntity = new()
        {
            FlowTypeId = input.FlowTypeId,
            CustomerId = input.CustomerId,
            CreatedBy = _currentUserService.AccountId,
            DateCreated = DateTime.Now,
        };

        _context.Flow.Add(flowEntity);
        await _context.SaveChangesAsync(cancellationToken);

        return new FlowItemDto();
    }
}