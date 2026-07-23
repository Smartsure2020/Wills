using Refit;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Http;

public interface IEstateCalculatorRestService
{
    [Post("/EstateCalculator/Calculate")]
    Task<EstateCalculatorOutput> Calculate(EstateCalculatorInput input);

    [Post("/EstateCalculator/Save")]
    Task<ApiResponse<EstateCalculatorSnapshotResponse>> Save(EstateCalculatorSaveRequest request);

    [Get("/EstateCalculator/Get")]
    Task<EstateCalculatorSnapshotResponse> Get(long snapshotId);

    [Get("/EstateCalculator/List")]
    Task<List<EstateCalculatorSnapshotListItem>> List(int? customerId, int? estateMatterId);
}
