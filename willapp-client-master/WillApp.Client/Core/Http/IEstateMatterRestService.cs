using Refit;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Http;

public interface IEstateMatterRestService
{
    [Post("/EstateMatter/Create")]
    Task<ApiResponse<int>> Create(EstateMatterCreateRequest request);

    [Get("/EstateMatter/Get")]
    Task<EstateMatterResponse> Get(int estateMatterId);

    [Get("/EstateMatter/List")]
    Task<List<EstateMatterListItem>> List();

    [Post("/EstateMatter/AssignOwner")]
    Task<ApiResponse<int>> AssignOwner(EstateMatterAssignRequest request);

    [Post("/EstateMatter/Close")]
    Task<ApiResponse<int>> Close(EstateMatterCloseRequest request);

    [Post("/EstateMatter/Reopen")]
    Task<ApiResponse<int>> Reopen(EstateMatterCloseRequest request);

    [Post("/EstateMatter/TransitionItem")]
    Task<ApiResponse<int>> TransitionItem(ChecklistItemTransitionRequest request);

    [Get("/EstateMatter/ItemHistory")]
    Task<List<ChecklistItemHistoryResponse>> ItemHistory(int checklistInstanceItemId);
}
