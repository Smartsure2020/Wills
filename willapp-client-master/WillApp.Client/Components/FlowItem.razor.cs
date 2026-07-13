using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using WillApp.Client.Core;
using WillApp.Client.Core.Enums;
using WillApp.Client.Core.Http.Contracts;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Components;

public sealed partial class FlowItem
{
    [Inject] private IFlowRestService _flowRestService { get; set; }
    [Inject] private INavigatorService Navigator { get; set; }
    [Inject] private IToastService ToastService { get; set; }

    [Parameter] public FlowDto FlowData { get; set; } = new();
    [Parameter] public EventCallback<int> OnSubmitComplete { get; set; }

    private async Task UpdateStage(int id)
    {
	    if (CurrentIdentity.IsCustomer) return;

	    try
	    {
		    var response = await _flowRestService.UpdateStage(new UpdateFlowStageRequest()
		    {
			    Id = id,
			    FlowControlId = FlowData.Id,
			    Applicable = true
		    });

		    if (!response.IsSuccessStatusCode)
		    {
			    ToastService.ShowError("Unable to update flow");
			    return;
		    }

		    ToastService.ShowSuccess("Flow Updated");
		    await OnSubmitComplete.InvokeAsync(FlowData.FlowTypeId);
	    }
	    catch (Exception e)
	    {
		    ToastService.ShowError("Unable to update flow");
	    }
    }
}
