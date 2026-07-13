namespace WillApp.Client.Core.Handlers;

public static class LoadingHandler
{
    public static bool IsLoading { get; private set; }

    public static void StartLoading() => IsLoading = true;
    public static void StopLoading() => IsLoading = false;
}