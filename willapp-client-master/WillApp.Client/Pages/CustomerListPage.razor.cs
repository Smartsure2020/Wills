using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Primitives;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

[Authorize]
public sealed partial class CustomerListPage
{
    [Inject] private ICustomerRestService _customerRestService { get; set; }
    [Inject] private IComponentService _componentService { get; set; }
    [Inject] private INavigatorService _navigator { get; set; }

    CustomersListRequest Request { get; set; } = new();

    PagedList<CustomerListItemDto> CustomerItems { get; set; } = new();
    private bool _hasLoaded;
    private string? _loadError;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();
            _loadError = null;
            await FetchDataAsync();
        }
        catch (Exception ex)
        {
            _loadError = "Customers could not be loaded from the local recovery API.";
        }
        finally
        {
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }

    private async Task FetchDataAsync()
        => CustomerItems = await _customerRestService.GetCustomers(Request);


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
            _loadError = "Customer search could not be completed against the local recovery API.";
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
            _loadError = "Customers could not be loaded from the local recovery API.";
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
            _loadError = "Customers could not be loaded from the local recovery API.";
        }
        finally
        {
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }
}
