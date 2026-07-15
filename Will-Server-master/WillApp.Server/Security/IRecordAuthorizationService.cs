namespace WillApp.Server.Security;

public interface IRecordAuthorizationService
{
    Task<bool> CanManageAllAsync(CancellationToken cancellationToken);
    Task<bool> CanAccessCustomerAsync(int customerId, CancellationToken cancellationToken);
    Task<bool> CanAccessDocumentAsync(long documentId, CancellationToken cancellationToken);
    Task<bool> CanAccessFlowControlAsync(int flowControlId, CancellationToken cancellationToken);
    Task<bool> CanAccessFlowItemAsync(int flowItemId, CancellationToken cancellationToken);
}
