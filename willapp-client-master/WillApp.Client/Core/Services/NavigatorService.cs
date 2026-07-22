using Microsoft.AspNetCore.Components;

namespace WillApp.Client.Core.Services;

public sealed class NavigatorService : INavigatorService
{
    private readonly NavigationManager _navManager;

    public NavigatorService(NavigationManager navManager)
    {
        _navManager = navManager;
    }

    public void GoHome() => _navManager.NavigateTo("/");
    public void GoToCalculator() => _navManager.NavigateTo("/calculator");
    public void GoToUsers() => _navManager.NavigateTo("/users/list");
    public void GoToCustomers() => _navManager.NavigateTo("/customer/list");
    public void GoToCustomerProfile(int id) => _navManager.NavigateTo($"/customer/profile/{id}");
    public void GoToCustomerCreate() => _navManager.NavigateTo("/customer/add");
    public void GoToFlows() => _navManager.NavigateTo("/flows/will/request");
    public void GoToExecutorFlow() => _navManager.NavigateTo("/flows/executor");
    public void GoToExecutorFlowItem(int flowId) => _navManager.NavigateTo($"/flows/executor/{flowId}");
    public void GoToTemplate() => _navManager.NavigateTo("/templates");
    public void GoToWillIntakeCreate() => _navManager.NavigateTo("/intake/create");
    public void GoToWillIntake(int id) => _navManager.NavigateTo($"/intake/{id}");
    public void GoToWillIntakeList() => _navManager.NavigateTo("/intake/list");
    public void GoToWillIntakeDetail(int id) => _navManager.NavigateTo($"/intake/detail/{id}");
    public void GoToEstateMatterList() => _navManager.NavigateTo("/estate/list");
    public void GoToEstateMatterDetail(int id) => _navManager.NavigateTo($"/estate/detail/{id}");
}