namespace WillApp.Client.Core.Models;

public sealed class LookupLoadState
{
    public LookupLoadState(string emptyMessage, string errorMessage)
    {
        EmptyMessage = emptyMessage;
        ErrorMessage = errorMessage;
    }

    public List<DropdownBase> Items { get; set; } = [];
    public bool IsLoading { get; set; }
    public bool HasLoaded { get; set; }
    public string? LoadError { get; set; }
    public string EmptyMessage { get; }
    public string ErrorMessage { get; }
}
