using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Layout;

public sealed partial class MainLayout
{
    [Inject] public ICurrentIdentityService _currentIdentityService { get; set; }
    [Inject] public IJSRuntime _jsRuntime { get; set; }

    private bool accountLoaded = false;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();

            await _currentIdentityService.ManageIdentityAsync();
            accountLoaded = true;
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private bool isMenuOpen = false;
    private async Task ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;
        if (isMenuOpen)
        {
            await _jsRuntime.InvokeVoidAsync("openMenu");
        }
        else
        {
            await _jsRuntime.InvokeVoidAsync("closeMenu");
        }
    }
}