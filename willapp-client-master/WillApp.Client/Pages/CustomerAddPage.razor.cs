using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Primitives;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

public sealed partial class CustomerAddPage
{
    [Inject] private IDataRestService _dataRestService { get; set; }
    [Inject] private IAccountRestService _accountRestService { get; set; }
    [Inject] private IIdentityService IdentityService { get; set; }
    [Inject] private ICustomerRestService _customerRestService { get; set; }
    [Inject] private INavigatorService _navigator { get; set; }
    [Inject] private IToastService _toastService { get; set; }
    [Inject] private IComponentService _componentService { get; set; }

    private CreateInternalIdentityRequest CreateInternalRequest { get; set; } = new();
    private List<DropdownBase> Countries { get; set; } = [];
    private List<DropdownBase> RelationTypes { get; set; } = [];
    private List<DropdownBase> MaritalStatuses { get; set; } = [];
    private List<DropdownBase> Wishes { get; set; } = [];
    private CustomerAddRequest Request { get; set; } = new();
    private PagedList<AccountDto> Accounts { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();

            var countryResult = _dataRestService.GetCountries(null);
            var maritalStatusResult = _dataRestService.GetMaritalStatuses();
            var relationTypeResult = _dataRestService.GetRelationTypes();
            var wishResult = _dataRestService.GetWishes();

            await Task.WhenAll(countryResult, maritalStatusResult, relationTypeResult, wishResult);

            Accounts = await _accountRestService.GetByTypeId(new BrokerRequest()
            {
                AccountTypeId = 2
            });

            Countries = countryResult.Result;
            MaritalStatuses = maritalStatusResult.Result;
            RelationTypes = relationTypeResult.Result;
            Wishes = wishResult.Result;

            Request.CountryId = 160;
            Request.Relations.Add(new RelationDto
            {
                RelationTypeId = 1
            });
        }
        catch (Exception)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private void OnAccountSelected(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            Request.AssignedTo = null;
            return;
        }

        Request.AssignedTo = id;
    }

    public async Task OnSubmit()
    {
        try
        {
            LoadingHandler.StartLoading();

            var response = await _customerRestService.AddCustomer(Request);

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _toastService.ShowToast(ToastLevel.Error, "Unable to create customer at this time");
                _navigator.GoToCustomers();
                return;
            }

            int customerId = response.Content;

            CreateInternalRequest.CustomerId = customerId;
            CreateInternalRequest.AccountTypeId = 3;
            CreateInternalRequest.FirstName = Request.FirstName;
            CreateInternalRequest.LastName = Request.LastName;
            CreateInternalRequest.Email = Request.Email;
            CreateInternalRequest.ContactNumber = Request.ContactNumber;

            AccountDto? accountDto = await IdentityService.CreateIdentity(CreateInternalRequest);

            _navigator.GoToCustomerProfile(customerId);
        }
        catch (Exception)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private void OnIDNumberSet(ChangeEventArgs args)
    {
        try
        {
            Request.IDNumber = args?.Value?.ToString() ?? string.Empty;
        }
        catch (Exception)
        {
            Request.IDNumber = string.Empty;
        }
    }

    private void OnIDNumberComplete()
        => Request.DateOfBirth = Request.IDNumber.ExtractDateOfBirth();

    private void AddRelation() => Request.Relations.Add(new());

    private void RemoveRelation(RelationDto relation) => Request.Relations.Remove(relation);

    private void OnTitleSelected(int id)
        => Request.Title = HandleTitle(id);

    private void OnCountrySelected(int id)
        => Request.CountryId = id;

    private void OnMaritalStatus(int id)
        => Request.MartialStatusId = id;

    private void OnWishSelected(int id)
        => Request.WishesId = id;

    private void OnIsSmokerSelected(int id) 
        => Request.IsSmoker = id == 0;

    private static void OnRelationSelection(int id, RelationDto relation)
        => relation.RelationTypeId = id;

    private static void OnRelationTitleSelected(int id, RelationDto relation)
        => relation.Title = HandleTitle(id);

    private static string HandleTitle(int id)
        => id switch
        {
            0 => "Mr",
            1 => "Ms",
            2 => "Mrs",
            3 => "Dr",
            _ => string.Empty
        };
}
