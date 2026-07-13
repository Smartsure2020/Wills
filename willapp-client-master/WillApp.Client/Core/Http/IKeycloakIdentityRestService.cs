using Refit;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Http.Contracts.Responses;

namespace WillApp.Client.Core.Http;

public interface IKeycloakIdentityRestService
{
    // Commands
    /// <summary>
    /// Create a keycloak account to retrieve the UserId from keycloak. An External Api
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [Post("/account/create")]
    Task<ApiResponse<BaseKeycloakIdentityResponse>> CreateAccount(CreateKeycloakIdentityRequest request);

    //[Put("/account/update")]
    //Task<ApiResponse<BaseKeycloakIdentityResponse>> UpdateAccount(UpdateKeycloakIdentityRequest request);

    [Delete("/account")]
    Task<ApiResponse<BaseKeycloakIdentityResponse>> DeleteAccount([Query] string userId);
}