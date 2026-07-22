using Refit;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Http;

public interface IWillIntakeRestService
{
    [Post("/WillIntake/CreateDraft")]
    Task<ApiResponse<int>> CreateDraft(WillIntakeCreateRequest request);

    [Get("/WillIntake/Get")]
    Task<WillIntakeResponse> Get(int intakeId);

    [Get("/WillIntake/List")]
    Task<List<WillIntakeListItem>> List();

    [Put("/WillIntake/UpdateDraft")]
    Task<ApiResponse<int>> UpdateDraft(int intakeId, [Body] WillIntakeCreateRequest request);

    [Post("/WillIntake/ValidateForReview")]
    Task<ApiResponse<WillIntakeValidationResult>> ValidateForReview(int intakeId);

    [Post("/WillIntake/Submit")]
    Task<ApiResponse<WillIntakeResponse>> Submit(int intakeId);

    [Post("/WillIntake/Reopen")]
    Task<ApiResponse<int>> Reopen(int intakeId);
}
