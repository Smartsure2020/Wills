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
    private bool _hasLoaded;
    private string? _loadError;
    OpenFlowRequest Request { get; set; } = new()
    {
        FlowTypeId = 3
    };

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();
            _loadError = null;


            await FetchDataAsync();
        }
        catch (Exception)
        {
            _loadError = "Executor flows could not be loaded from the local recovery API.";
        }
        finally
        {
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }

    private async Task FetchDataAsync()
        => OpenFlows = await _flowRestService.GetOpenFlows(Request);

}
