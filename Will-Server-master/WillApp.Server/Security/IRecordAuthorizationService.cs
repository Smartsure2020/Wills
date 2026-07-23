namespace WillApp.Server.Security;

public interface IRecordAuthorizationService
{
    Task<bool> CanManageAllAsync(CancellationToken cancellationToken);
    Task<bool> CanAccessAccountAsync(string accountId, CancellationToken cancellationToken);
    Task<bool> CanAccessCustomerAsync(int customerId, CancellationToken cancellationToken);
    Task<bool> CanAccessDocumentAsync(long documentId, CancellationToken cancellationToken);
    Task<bool> CanAccessFlowControlAsync(int flowControlId, CancellationToken cancellationToken);
    Task<bool> CanAccessFlowItemAsync(int flowItemId, CancellationToken cancellationToken);
    Task<bool> CanAttachDocumentToFlowItemAsync(int customerId, int flowItemId, CancellationToken cancellationToken);
    Task<bool> CanAccessFlowItemDocumentAsync(int flowItemId, long documentId, CancellationToken cancellationToken);
    Task<bool> CanAccessEstateMatterAsync(int estateMatterId, CancellationToken cancellationToken);
    Task<bool> CanAccessChecklistItemAsync(int checklistInstanceItemId, CancellationToken cancellationToken);
    Task<bool> CanAccessEstateCalculationSnapshotAsync(long snapshotId, CancellationToken cancellationToken);
}
