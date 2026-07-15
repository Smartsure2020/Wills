using WillApp.Client.Core.Http;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Services;

public sealed class IdentityService : IIdentityService
{
    private readonly IKeycloakIdentityRestService _keycloakIdentityRestService;
    private readonly IAccountRestService _accountRestService;

    public IdentityService(IKeycloakIdentityRestService keycloakIdentityRestService, IAccountRestService accountRestService)
    {
        _keycloakIdentityRestService = keycloakIdentityRestService;
        _accountRestService = accountRestService;
    }

    public async Task<AccountDto?> CreateIdentity(CreateInternalIdentityRequest identityRequest)
    {
#if RECOVERY_LOCAL
        return await Task.FromResult<AccountDto?>(null);
#else
        try
        {
            CreateKeycloakIdentityRequest keyCloakRequest = new()
            {
                FirstName = identityRequest.FirstName,
                LastName = identityRequest.LastName,
                EmailAddress = identityRequest.Email,
                Username = identityRequest.Email,
                Password = Guid.NewGuid().ToString("N")
            };

            var response = await _keycloakIdentityRestService.CreateAccount(keyCloakRequest);

            if (response.StatusCode != System.Net.HttpStatusCode.OK || response.Content is null) return null;

            var responseData = response.Content;

            CreateInternalIdentityRequest internalRequest = new()
            {
                AccountTypeId = identityRequest.AccountTypeId,
                CustomerId = identityRequest.CustomerId,
                KeycloakId = responseData.UserId,
                Email = identityRequest.Email,
                FirstName = identityRequest.FirstName,
                LastName = identityRequest.LastName,
                ManageAll = identityRequest.ManageAll,
                ContactNumber = identityRequest.ContactNumber,
                Username = identityRequest.Email
            };

            var internalResponse = await _accountRestService.Create(internalRequest);

            return internalResponse.StatusCode != System.Net.HttpStatusCode.OK
                ? null
                : internalResponse.Content;
        }
        catch (Exception ex)
        {
            return null;
        }
#endif
    }
}
