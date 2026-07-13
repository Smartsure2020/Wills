using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Http.Contracts;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Primitives;

namespace WillApp.Client.Pages;

[Authorize]
public sealed partial class ExecutorFlow
{
    [Inject] public IFlowRestService _flowRestService { get; set; }

    PagedList<FlowDto> OpenFlows { get; set; } = new();
    OpenFlowRequest Request { get; set; } = new()
    {
        FlowTypeId = 3
    };

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();


            await FetchDataAsync();
        }
        catch (Exception)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task FetchDataAsync()
        => OpenFlows = await _flowRestService.GetOpenFlows(Request);

}