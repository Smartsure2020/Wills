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

    public async Task<bool> CanAccessAccountAsync(string accountId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        var currentAccountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(currentAccountId)) return false;

        if (string.Equals(currentAccountId, accountId, StringComparison.Ordinal))
        {
            return await _context.Account
                .AnyAsync(c => c.Id == currentAccountId && c.Active, cancellationToken);
        }

        return await CanManageAllAsync(cancellationToken);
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

    public async Task<bool> CanAttachDocumentToFlowItemAsync(int customerId, int flowItemId, CancellationToken cancellationToken)
    {
        if (customerId <= 0 || flowItemId <= 0) return false;

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        return await _context.FlowItem
            .Where(c => c.Id == flowItemId && c.FlowControl.CustomerId == customerId)
            .AnyAsync(c => c.FlowControl.AssignedTo == accountId
                || c.FlowControl.CreatedBy == accountId
                || c.FlowControl.Customer.AssignedTo == accountId
                || c.FlowControl.Customer.CreatedBy == accountId
                || _context.Account.Any(a => a.Id == accountId && a.Active && a.ManageAll),
                cancellationToken);
    }

    public async Task<bool> CanAccessFlowItemDocumentAsync(int flowItemId, long documentId, CancellationToken cancellationToken)
    {
        if (flowItemId <= 0 || documentId <= 0) return false;

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        return await _context.FlowItemDocument
            .Where(c => c.FlowItemId == flowItemId
                && c.DocumentId == documentId
                && c.Document.Active
                && c.Document.CustomerId == c.FlowItem.FlowControl.CustomerId)
            .AnyAsync(c => c.Document.CreatedBy == accountId
                || c.Document.Customer.AssignedTo == accountId
                || c.Document.Customer.CreatedBy == accountId
                || c.FlowItem.FlowControl.AssignedTo == accountId
                || c.FlowItem.FlowControl.CreatedBy == accountId
                || _context.Account.Any(a => a.Id == accountId && a.Active && a.ManageAll),
                cancellationToken);
    }

    public async Task<bool> CanAccessEstateMatterAsync(int estateMatterId, CancellationToken cancellationToken)
    {
        if (estateMatterId <= 0) return false;

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        return await _context.EstateMatter
            .Where(c => c.Id == estateMatterId)
            .AnyAsync(c => c.AssignedOwner == accountId
                || c.CreatedBy == accountId
                || c.Customer.AssignedTo == accountId
                || c.Customer.CreatedBy == accountId
                || _context.Account.Any(a => a.Id == accountId && a.Active && a.ManageAll),
                cancellationToken);
    }

    public async Task<bool> CanAccessChecklistItemAsync(int checklistInstanceItemId, CancellationToken cancellationToken)
    {
        if (checklistInstanceItemId <= 0) return false;

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        return await _context.ChecklistInstanceItem
            .Where(c => c.Id == checklistInstanceItemId)
            .AnyAsync(c => c.ChecklistInstance.EstateMatter.AssignedOwner == accountId
                || c.ChecklistInstance.EstateMatter.CreatedBy == accountId
                || c.ChecklistInstance.EstateMatter.Customer.AssignedTo == accountId
                || c.ChecklistInstance.EstateMatter.Customer.CreatedBy == accountId
                || _context.Account.Any(a => a.Id == accountId && a.Active && a.ManageAll),
                cancellationToken);
    }

    // Authorizes through the linked Customer and/or Estate Matter's existing authorization
    // chain -- no new privileged role is introduced for the estate calculator
    // (RECOVERY_GATE5B2C_HANDOFF/06 § Authorization mirror).
    public async Task<bool> CanAccessEstateCalculationSnapshotAsync(long snapshotId, CancellationToken cancellationToken)
    {
        if (snapshotId <= 0) return false;

        var accountId = _currentUserService.AccountId;
        if (string.IsNullOrWhiteSpace(accountId)) return false;

        return await _context.EstateCalculationSnapshot
            .Where(c => c.Id == snapshotId)
            .AnyAsync(c => (c.Customer != null && (c.Customer.AssignedTo == accountId || c.Customer.CreatedBy == accountId))
                || (c.EstateMatter != null && (c.EstateMatter.AssignedOwner == accountId || c.EstateMatter.CreatedBy == accountId
                    || c.EstateMatter.Customer.AssignedTo == accountId || c.EstateMatter.Customer.CreatedBy == accountId))
                || c.CreatedBy == accountId
                || _context.Account.Any(a => a.Id == accountId && a.Active && a.ManageAll),
                cancellationToken);
    }
}
