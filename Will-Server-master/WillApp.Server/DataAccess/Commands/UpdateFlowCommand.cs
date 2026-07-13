using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Enums;
using WillApp.Server.DataAccess.Errors;
using WillApp.Server.Shared.Errors;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.DataAccess.Commands;

public sealed class UpdateFlowCommand : IDbCommand<UpdateFlowRequestDto, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UpdateFlowCommand(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> ExecuteAsync(UpdateFlowRequestDto input, CancellationToken cancellationToken)
    {
        Flow? flow = await _context.Flow
            .Where(c => c.Id == input.FlowId)
            .FirstOrDefaultAsync(cancellationToken);

        if (flow is null) return Result.Failure<bool>(DomainErrors.EntityNotFound);

        switch (input.FlowStage)
        {
            case FlowEnum.ClientConfirm:
                flow.ClientConfirmId = _currentUserService.AccountId;
                flow.ClientConfirmDate = DateTime.Now;
                break;
            case FlowEnum.Received:
                flow.ReceivedId = _currentUserService.AccountId;
                flow.ReceivedDate = DateTime.Now;
                break;
            case FlowEnum.DraftSent:
                flow.DraftSentId = _currentUserService.AccountId;
                flow.DraftSentDate = DateTime.Now;
                break;
            case FlowEnum.DraftApproved:
                flow.DraftConfirmId = _currentUserService.AccountId;
                flow.DraftConfirmDate = DateTime.Now;
                break;
            case FlowEnum.FinalSent:
                flow.FinalSentId = _currentUserService.AccountId;
                flow.FinalSentDate = DateTime.Now;
                break;
            case FlowEnum.FinalApproved:
                flow.FinalConfirmId = _currentUserService.AccountId;
                flow.FinalConfirmDate = DateTime.Now;
                break;
            case FlowEnum.Signed:
                flow.SignedId = _currentUserService.AccountId;
                flow.SignedDate = DateTime.Now;
                break;
            case FlowEnum.Verified:
                flow.VerifiedId = _currentUserService.AccountId;
                flow.VerifiedDate = DateTime.Now;
                break;
            case FlowEnum.ClientVerified:
                flow.FinalVerifiedId = _currentUserService.AccountId;
                flow.FinalVerifiedDate = DateTime.Now;
                break;
            default:
                return Result.Failure<bool>(ValidationError.InvalidParam);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}