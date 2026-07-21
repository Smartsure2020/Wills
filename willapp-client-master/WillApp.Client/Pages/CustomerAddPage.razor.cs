using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Primitives;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

public sealed partial class CustomerAddPage
{
    [Inject] private IDataRestService _dataRestService { get; set; } = null!;
    [Inject] private IAccountRestService _accountRestService { get; set; } = null!;
    [Inject] private IIdentityService IdentityService { get; set; } = null!;
    [Inject] private ICustomerRestService _customerRestService { get; set; } = null!;
    [Inject] private INavigatorService _navigator { get; set; } = null!;
    [Inject] private IToastService _toastService { get; set; } = null!;
    [Inject] private IJSRuntime _jsRuntime { get; set; } = null!;

    private CreateInternalIdentityRequest CreateInternalRequest { get; set; } = new();
    private CustomerAddRequest Request { get; set; } = new() { CountryId = 0 };
    private PagedList<AccountDto> Accounts { get; set; } = new();

    private LookupLoadState Countries { get; } = new(
        "No country options configured for this environment.",
        "Could not load country options. Retry.");
    private LookupLoadState MaritalStatuses { get; } = new(
        "No marital-status options configured for this environment.",
        "Could not load marital statuses. Retry.");
    private LookupLoadState RelationTypes { get; } = new(
        "No relationship options configured for this environment.",
        "Could not load relationship options. Retry.");
    private LookupLoadState Wishes { get; } = new(
        "Wishes structure pending management approval.",
        "Could not load wishes status. Retry.");

    private bool AccountsLoading { get; set; }
    private string? AccountsError { get; set; }
    private bool IsSubmitting { get; set; }
    private string? SubmitError { get; set; }

    protected override async Task OnInitializedAsync()
    {
        LoadingHandler.StartLoading();

        try
        {
            await Task.WhenAll(
                LoadLookupAsync(Countries, () => _dataRestService.GetCountries(null)),
                LoadLookupAsync(MaritalStatuses, _dataRestService.GetMaritalStatuses),
                LoadLookupAsync(RelationTypes, _dataRestService.GetRelationTypes),
                LoadLookupAsync(Wishes, _dataRestService.GetWishes));

            await LoadAccountsAsync();
        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task LoadLookupAsync(LookupLoadState state, Func<Task<List<DropdownBase>>> loader)
    {
        state.IsLoading = true;
        state.HasLoaded = false;
        state.LoadError = null;

        try
        {
            state.Items = await loader();
            state.HasLoaded = true;
        }
        catch
        {
            state.Items = [];
            state.HasLoaded = true;
            state.LoadError = state.ErrorMessage;
        }
        finally
        {
            state.IsLoading = false;
        }
    }

    private async Task LoadAccountsAsync()
    {
        AccountsLoading = true;
        AccountsError = null;

        try
        {
            Accounts = await _accountRestService.GetByTypeId(new BrokerRequest { AccountTypeId = 2 });
        }
        catch
        {
            AccountsError = "Unable to load brokers.";
        }
        finally
        {
            AccountsLoading = false;
        }
    }

    private Task RetryCountries()
        => LoadLookupAsync(Countries, () => _dataRestService.GetCountries(null));

    private Task RetryMaritalStatuses()
        => LoadLookupAsync(MaritalStatuses, _dataRestService.GetMaritalStatuses);

    private Task RetryRelationTypes()
        => LoadLookupAsync(RelationTypes, _dataRestService.GetRelationTypes);

    private Task RetryWishes()
        => LoadLookupAsync(Wishes, _dataRestService.GetWishes);

    private void OnAccountSelected(ChangeEventArgs args)
        => Request.AssignedTo = args.Value?.ToString() ?? string.Empty;

    public async Task OnSubmit()
    {
        if (IsSubmitting)
        {
            return;
        }

        IsSubmitting = true;
        SubmitError = null;
        LoadingHandler.StartLoading();

        try
        {
            var response = await _customerRestService.AddCustomer(Request);

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                SubmitError = "One or more values could not be validated. Please check your selections and try again.";
                _toastService.ShowToast(ToastLevel.Warning, SubmitError);
                return;
            }

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                SubmitError = "Unable to create customer at this time. Please try again or contact support if the problem continues.";
                _toastService.ShowToast(ToastLevel.Error, SubmitError);
                return;
            }

            int customerId = response.Content;

            CreateInternalRequest.CustomerId = customerId;
            CreateInternalRequest.AccountTypeId = 3;
            CreateInternalRequest.FirstName = Request.FirstName;
            CreateInternalRequest.LastName = Request.LastName;
            CreateInternalRequest.Email = Request.Email;
            CreateInternalRequest.ContactNumber = Request.ContactNumber;

            await IdentityService.CreateIdentity(CreateInternalRequest);
            _toastService.ShowToast(ToastLevel.Success, "Customer created successfully");
            _navigator.GoToCustomerProfile(customerId);
        }
        catch
        {
            SubmitError = "Unable to create customer at this time. Please try again or contact support if the problem continues.";
            _toastService.ShowToast(ToastLevel.Error, SubmitError);
        }
        finally
        {
            IsSubmitting = false;
            LoadingHandler.StopLoading();
        }
    }

    private void OnIDNumberSet(ChangeEventArgs args)
        => Request.IDNumber = args.Value?.ToString() ?? string.Empty;

    private void OnIDNumberComplete()
        => Request.DateOfBirth = Request.IDNumber.ExtractDateOfBirth();

    private void AddRelation()
        => Request.Relations.Add(new RelationDto());

    private async Task RemoveRelationAsync(RelationDto relation)
    {
        var hasEnteredData = relation.RelationTypeId > 0
            || !string.IsNullOrWhiteSpace(relation.Title)
            || !string.IsNullOrWhiteSpace(relation.FirstName)
            || !string.IsNullOrWhiteSpace(relation.LastName)
            || !string.IsNullOrWhiteSpace(relation.Email)
            || !string.IsNullOrWhiteSpace(relation.ContactNumber);

        if (hasEnteredData && !await _jsRuntime.InvokeAsync<bool>("confirm", "Remove this family member and its entered details?"))
        {
            return;
        }

        Request.Relations.Remove(relation);
    }

    private void OnTitleSelected(ChangeEventArgs args)
        => Request.Title = args.Value?.ToString() ?? string.Empty;

    private void OnCountrySelected(ChangeEventArgs args)
        => Request.CountryId = ParseLookupId(args);

    private void OnMaritalStatus(ChangeEventArgs args)
        => Request.MartialStatusId = ParseLookupId(args);

    private void OnWishSelected(ChangeEventArgs args)
        => Request.WishesId = ParseLookupId(args);

    private void OnIsSmokerSelected(ChangeEventArgs args)
        => Request.IsSmoker = args.Value?.ToString() == "0";

    private static void OnRelationSelection(ChangeEventArgs args, RelationDto relation)
        => relation.RelationTypeId = ParseLookupId(args);

    private static void OnRelationTitleSelected(ChangeEventArgs args, RelationDto relation)
        => relation.Title = args.Value?.ToString() ?? string.Empty;

    private static int ParseLookupId(ChangeEventArgs args)
        => int.TryParse(args.Value?.ToString(), out var id) ? id : 0;
}
