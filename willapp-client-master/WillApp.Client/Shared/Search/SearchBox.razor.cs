using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components;

namespace WillApp.Client.Shared.Search;

public sealed partial class SearchBox
{
    [Parameter] public EventCallback<string> OnSearch { get; set; }

    private string SearchBoxText { get; set; }

    private async Task Search()
    {
        await InvokeSearchAsync();
    }

    private async Task SearchByKeyPress(KeyboardEventArgs args)
    {
        if (args.Key == "Enter")
            await InvokeSearchAsync();
    }

    private async Task InvokeSearchAsync()
    {
        await OnSearch.InvokeAsync(SearchBoxText);

        SearchBoxText = string.Empty;
    }
}
