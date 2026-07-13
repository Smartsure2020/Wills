using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Services;

public sealed class CurrentIdentityService : ICurrentIdentityService
{
    private readonly ILocalStorageService _localStorageService;
    private readonly IAccountRestService _accountRestService;
    private readonly AuthenticationStateProvider _authenticationStateProvider;
    private const string accountKey = nameof(accountKey);

    public CurrentIdentityService(ILocalStorageService localStorageService, IAccountRestService accountRestService, AuthenticationStateProvider authenticationStateProvider)
    {
        _localStorageService = localStorageService;
        _accountRestService = accountRestService;
        _authenticationStateProvider = authenticationStateProvider;
    }

    public async Task<AccountDto> ManageIdentityAsync()
    {
        try
        {
            var currentAccount = await _localStorageService.GetItemAsync<AccountDto>(accountKey);

            if (currentAccount is not null)
            {
                SetIdentity(currentAccount);
                return currentAccount;
            }

            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (user.Identity is not null && user.Identity.IsAuthenticated)
            {
                var account = await _accountRestService.GetCurrent();
                await _localStorageService.SetItemAsync(accountKey, account);
                SetIdentity(account);
                return account;
            }
        }
        catch (Exception e)
        {

        }

        return new AccountDto();
    }

    private static void SetIdentity(AccountDto accountDto)
    {
        CurrentIdentity.Name = accountDto.FirstName;
        CurrentIdentity.CustomerId = accountDto.CustomerId;
        CurrentIdentity.IsCustomer = accountDto.CustomerId != 0;
        CurrentIdentity.ManageAll = accountDto.ManageAll;
    }
}