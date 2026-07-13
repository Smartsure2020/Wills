using Microsoft.JSInterop;
using WillApp.Client.Core.Extensions;

namespace WillApp.Client.Core.Services;

public sealed class ComponentService : IComponentService
{
    private readonly IJSRuntime _jsRuntime;

    public ComponentService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public void SwitchState(ref bool state)
        => state = !state;

    public ValueTask OpenNewTab(string uri)
        => _jsRuntime.Open(uri);

    public void StartLoading()
        => LoadingHandler.StartLoading();

    public void StopLoading()
        =>  LoadingHandler.StopLoading();
}