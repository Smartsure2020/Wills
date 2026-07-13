namespace WillApp.Client.Core.Services;

public interface IComponentService
{
    void SwitchState(ref bool state);
    ValueTask OpenNewTab(string uri);
    void StartLoading();
    void StopLoading();
}