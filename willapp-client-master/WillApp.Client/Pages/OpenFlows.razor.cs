using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Enums;
using WillApp.Client.Core.Http.Contracts;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Primitives;

namespace WillApp.Client.Pages;

public sealed partial class OpenFlows
{
    [Inject] public IFlowRestService _flowRestService { get; set; }

    PagedList<FlowDto> Flows { get; set; } = new();
    private bool _hasLoaded;
    private string? _loadError;

    OpenFlowRequest Request { get; set; } = new()
    {
        FlowTypeId = 1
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
            _loadError = "Flows could not be loaded from the local recovery API.";
		}
		finally
		{
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }

    private async Task FetchDataAsync() => Flows = await _flowRestService.GetOpenFlows(Request);

    private async Task OnSearch(string searchText)
    {
        await LoadAsync(async () =>
        {
            Request.SearchText = searchText;
            await FetchDataAsync();
        });
    }

    private async Task OnRequestState(int id)
    {
        await LoadAsync(async () =>
        {
            Request.Stage = (FlowEnum)id;
            await FetchDataAsync();
        });
    }

    private async Task OnStageSelected(int id)
    {
        await LoadAsync(async () =>
        {
            Request.Stage = id switch
            {
                (int)FlowEnum.None => FlowEnum.None,
                (int)FlowEnum.ClientConfirm => FlowEnum.ClientConfirm,
                (int)FlowEnum.Received => FlowEnum.Received,
                (int)FlowEnum.DraftSent => FlowEnum.DraftSent,
                (int)FlowEnum.DraftApproved => FlowEnum.DraftApproved,
                (int)FlowEnum.FinalSent => FlowEnum.FinalSent,
                (int)FlowEnum.FinalApproved => FlowEnum.FinalApproved,
                (int)FlowEnum.Signed => FlowEnum.Signed,
                (int)FlowEnum.Verified => FlowEnum.Verified,
                (int)FlowEnum.ClientVerified => FlowEnum.ClientVerified,
                _ => FlowEnum.None
            };

            await FetchDataAsync();
        });
    }

    private async Task Reset()
    {
        await LoadAsync(async () =>
        {
            Request = new();
            await FetchDataAsync();
        });
    }

    private async Task LoadAsync(Func<Task> action)
    {
        try
        {
            LoadingHandler.StartLoading();
            _loadError = null;
            await action();
        }
        catch (Exception)
        {
            _loadError = "Flows could not be loaded from the local recovery API.";
        }
        finally
        {
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }
}
