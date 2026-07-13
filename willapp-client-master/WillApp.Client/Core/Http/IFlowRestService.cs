using Refit;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Primitives;

namespace WillApp.Client.Core.Http.Contracts;

public interface IFlowRestService
{
    [Get("/Flow/OneFlow")]
    Task<FlowDto> GetOneFlow(int flowId);

    [Get("/Flow/OpenFlows")]
    Task<PagedList<FlowDto>> GetOpenFlows([Query] OpenFlowRequest request);

    [Post("/Flow/CreateControl")]
    Task<ApiResponse<string>> CreateControl(CreateFlowRequest request);

    [Post("/Flow/UpdateStage")]
    Task<ApiResponse<bool>> UpdateStage(UpdateFlowStageRequest request);

    [Get("/Flow/GetByCustomer")]
    Task<FlowDto> GetByCustomer([Query] GetCustomerRequest request);

    // Old
    [Get("/Flow/OldOpenFlows")]
    Task<List<FlowItemDto>> GetOldOpenFlows([Query] OpenFlowRequest request);

    [Post("/Flow/Create")]
    Task<ApiResponse<FlowItemDto>> Create(CreateFlowRequest request);
}
