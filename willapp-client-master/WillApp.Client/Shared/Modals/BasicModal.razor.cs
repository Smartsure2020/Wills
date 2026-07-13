using Microsoft.AspNetCore.Components;

namespace WillApp.Client.Shared.Modals;

public sealed partial class BasicModal
{
    [Parameter] public string Title { get; set; }
    [Parameter] public RenderFragment Content { get; set; }
    [Parameter] public bool IsOpen { get; set; }
    [Parameter] public EventCallback<bool> OnClose { get; set; }

    string CssClass => IsOpen ? "show" : "hide";

    private async Task OnCloseClick()
    {
        IsOpen = false;
        await OnClose.InvokeAsync(false);
    }
}
