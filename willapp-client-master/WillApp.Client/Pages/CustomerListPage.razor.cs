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

    PagedList<CustomerDto> CustomerItems { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();
            await FetchDataAsync();
        }
        catch (Exception ex)
        {

        }
        finally
        {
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

            Request.SearchText = searchText;
            await FetchDataAsync();
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task OnPageChange(int pageNumber)
    {
        Request.PageNumber = pageNumber;
        await FetchDataAsync();
    }

    private async Task ResetFilters()
    {
        try
        {
            LoadingHandler.StartLoading();

            Request.SearchText = null;
            await FetchDataAsync();
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }
}
