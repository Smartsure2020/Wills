using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Security;

public sealed class RecordAuthorizationService : IRecordAuthorizationService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RecordAuthorizationService(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<bool> CanManageAllAsync(CancellationToken cancellationToken)
    {
        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        return await _context.Account
            .Where(c => c.Id == accountId && c.Active)
            .Select(c => c.ManageAll)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> CanAccessCustomerAsync(int customerId, CancellationToken cancellationToken)
    {
        if (customerId <= 0) return false;

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        return await _context.Customer
            .Where(c => c.Id == customerId && c.Active)
            .AnyAsync(c => c.AssignedTo == accountId
                || c.CreatedBy == accountId
                || _context.Account.Any(a => a.Id == accountId && a.Active && a.ManageAll),
                cancellationToken);
    }

    public async Task<bool> CanAccessDocumentAsync(long documentId, CancellationToken cancellationToken)
    {
        if (documentId <= 0) return false;

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        return await _context.Document
            .Where(c => c.Id == documentId && c.Active)
            .AnyAsync(c => c.CreatedBy == accountId
                || c.Customer.AssignedTo == accountId
                || c.Customer.CreatedBy == accountId
                || _context.Account.Any(a => a.Id == accountId && a.Active && a.ManageAll),
                cancellationToken);
    }

    public async Task<bool> CanAccessFlowControlAsync(int flowControlId, CancellationToken cancellationToken)
    {
        if (flowControlId <= 0) return false;

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        return await _context.FlowControl
            .Where(c => c.Id == flowControlId)
            .AnyAsync(c => c.AssignedTo == accountId
                || c.CreatedBy == accountId
                || c.Customer.AssignedTo == accountId
                || c.Customer.CreatedBy == accountId
                || _context.Account.Any(a => a.Id == accountId && a.Active && a.ManageAll),
                cancellationToken);
    }

    public async Task<bool> CanAccessFlowItemAsync(int flowItemId, CancellationToken cancellationToken)
    {
        if (flowItemId <= 0) return false;

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        return await _context.FlowItem
            .Where(c => c.Id == flowItemId)
            .AnyAsync(c => c.FlowControl.AssignedTo == accountId
                || c.FlowControl.CreatedBy == accountId
                || c.FlowControl.Customer.AssignedTo == accountId
                || c.FlowControl.Customer.CreatedBy == accountId
                || _context.Account.Any(a => a.Id == accountId && a.Active && a.ManageAll),
                cancellationToken);
    }
}
