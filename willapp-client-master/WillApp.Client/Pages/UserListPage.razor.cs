using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Primitives;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

public sealed partial class UserListPage : ComponentBase
{
    [Inject] private IAccountRestService AccountRestService { get; set; }
    [Inject] private IIdentityService IdentityService { get; set; }
    [Inject] private IComponentService ComponentService { get; set; }
    [Inject] private IJSRuntime JSRuntime { get; set; }
    [Inject] private IToastService ToastService { get; set; }

    private PagedList<AccountDto> Accounts { get; set; } = new();
    private bool _hasLoaded;
    private string? _loadError;

    private BrokerRequest Request { get; set; } = new()
    {
        AccountTypeId = 2
    };

    private bool _addModal, _updateModal;
    private CreateInternalIdentityRequest CreateInternalRequest { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();
            _loadError = null;
            await FetchDataAsync();
        }
        catch (Exception e)
        {
            _loadError = "Users could not be loaded from the local recovery API.";
        }
        finally
        {
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }

    private async Task FetchDataAsync()
        => Accounts = await AccountRestService.GetByTypeId(Request);

    private void OnAddClick()
    {
        CreateInternalRequest = new CreateInternalIdentityRequest();
        ComponentService.SwitchState(ref _addModal);
    }

    private UpdateAccountRequest SelectedAccount { get; set; } = new();

    private void OnUpdateClick(AccountDto selection)
    {
        SelectedAccount.Id = selection.AccountId;
        SelectedAccount.FirstName = selection.FirstName;
        SelectedAccount.LastName = selection.LastName;
        SelectedAccount.Email = selection.Email;
        SelectedAccount.ContactNumber = selection.ContactNumber;
        SelectedAccount.ManageAll = selection.ManageAll;

        ComponentService.SwitchState(ref _updateModal);
    }

    private async Task CreateIdentityAsync()
    {
        try
        {
            LoadingHandler.StartLoading();

            CreateInternalRequest.AccountTypeId = 2;
            AccountDto? accountDto = await IdentityService.CreateIdentity(CreateInternalRequest);

            if (accountDto is null)
	        {
		        ToastService.ShowToast(ToastLevel.Error, "Unable to create new account at this time");
		        return;
	        }

            CreateInternalRequest = new CreateInternalIdentityRequest();
            ToastService.ShowToast(ToastLevel.Success, "Account created");
            await FetchDataAsync();
            OnAddClick();
        }
        catch (Exception ex)
        {
            ToastService.ShowToast(ToastLevel.Error, ex.Message);
        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task UpdateIdentityAsync()
    {
        try
        {
            LoadingHandler.StartLoading();

            CreateInternalRequest.AccountTypeId = 2;
            var response = await AccountRestService.UpdateAccount(SelectedAccount);

            if (!response.IsSuccessStatusCode)
            {
                ToastService.ShowToast(ToastLevel.Error, "Unable to update account at this time");
                return;
            }

            SelectedAccount = new();
            ToastService.ShowToast(ToastLevel.Success, "Account updated");
            await FetchDataAsync();
            ComponentService.SwitchState(ref _updateModal);
        }
        catch (Exception ex)
        {
            ToastService.ShowToast(ToastLevel.Error, ex.Message);
        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task OnSearch(string searchText)
    {
        try
        {
            LoadingHandler.StartLoading();
            _loadError = null;

            Request.SearchText = searchText;
            await FetchDataAsync();
        }
        catch (Exception e)
        {
            _loadError = "User search could not be completed against the local recovery API.";
        }
        finally
        {
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }

    private async Task OnPageChange(int pageNumber)
    {
        try
        {
            LoadingHandler.StartLoading();
            _loadError = null;
            Request.PageNumber = pageNumber;
            await FetchDataAsync();
        }
        catch (Exception)
        {
            _loadError = "Users could not be loaded from the local recovery API.";
        }
        finally
        {
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }

    private async Task ResetFilters()
    {
        try
        {
            LoadingHandler.StartLoading();
            _loadError = null;

            Request.SearchText = null;
            await FetchDataAsync();
        }
        catch (Exception e)
        {
            _loadError = "Users could not be loaded from the local recovery API.";
        }
        finally
        {
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }
}
