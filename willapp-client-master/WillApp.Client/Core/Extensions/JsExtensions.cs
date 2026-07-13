using Microsoft.JSInterop;

namespace WillApp.Client.Core.Extensions;

public static class JsExtensions
{
    public static async ValueTask SetTabState(this IJSRuntime jSRuntime, string prevTab, string currentTab, string cssClass)
    => await jSRuntime.InvokeVoidAsync("setTabState", prevTab, currentTab, cssClass);

    public static ValueTask Open(this IJSRuntime jsRuntime, string link)
        => jsRuntime.InvokeVoidAsync("open", link);

    public static ValueTask<bool> OpenConfirm(this IJSRuntime jsRuntime)
        => jsRuntime.InvokeAsync<bool>("openConfirm");

    public static ValueTask<bool> OpenConfirm(this IJSRuntime jsRuntime, string message)
        => jsRuntime.InvokeAsync<bool>("confirm", message);

    public static ValueTask<bool> SetLoadingState(this IJSRuntime jsRuntime, bool state)
        => jsRuntime.InvokeAsync<bool>("setLoadingState", state);
    
    public static ValueTask<bool> OpenLoadingState(this IJSRuntime jsRuntime)
        => jsRuntime.InvokeAsync<bool>("openLoadingPanel");

    public static ValueTask<bool> CloseLoadingState(this IJSRuntime jsRuntime)
    => jsRuntime.InvokeAsync<bool>("closeLoadingPanel");

    public static ValueTask GenerateFile(this IJSRuntime jSRuntime, string fileName, string fileBytes, string contentType)
        => jSRuntime.InvokeVoidAsync("generateFile", fileName, fileBytes, contentType);
}
