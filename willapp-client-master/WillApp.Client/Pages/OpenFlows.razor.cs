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

    OpenFlowRequest Request { get; set; } = new()
    {
        FlowTypeId = 1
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

    private async Task FetchDataAsync() => Flows = await _flowRestService.GetOpenFlows(Request);

    private async Task OnSearch(string searchText)
    {
        Request.SearchText = searchText;
        await FetchDataAsync();
    }

    private async Task OnRequestState(int id)
    {
        Request.Stage = (FlowEnum)id;
        await FetchDataAsync();
    }

    private async Task OnStageSelected(int id)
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
    }

    private async Task Reset()
    {
        Request = new();
        await FetchDataAsync();
    }
}
