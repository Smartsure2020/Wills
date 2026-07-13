using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Components;

public partial class PredictiveCustomerSearch : ComponentBase
{
    [Inject] private ICustomerRestService _customerRestService { get; set; }
    [Inject] private IJSRuntime _jsRuntime { get; set; }

    [Parameter] public EventCallback<(int id, string text)> OnSelected { get; set; }
    [Parameter] public EventCallback<string> OnTextSearch { get; set; }

    private string SearchText { get; set; } = string.Empty;
    private List<CustomerDto> Options { get; set; } = [];

    private int selectedIndex = -1;
    private ElementReference optionContainerRef;

    private async Task OnFill(ChangeEventArgs args)
    {
        try
        {
            if (args.Value is null) return;

            var arg = args.Value?.ToString()?.ToLower();
            SearchText = arg ?? string.Empty;

            Options = arg?.Length switch
            {
                >= 2 => await _customerRestService.Search(SearchText),
                0 => [],
                _ => Options
            };
        }
        catch (Exception)
        {
            Options = [];
        }
    }

    private async Task OnKeyDown(KeyboardEventArgs e)
    {
        try
        {
            if (e.Key == "ArrowDown" && selectedIndex < Options.Count - 1)
            {
                selectedIndex++;
                await ScrollToSelectedOption();
            }
            else if (e.Key == "ArrowUp" && selectedIndex > 0)
            {
                selectedIndex--;
                await ScrollToSelectedOption();
            }
            else if (e.Key == "Enter" && selectedIndex != -1)
            {
                var selectedItem = Options[selectedIndex];
                await OnSelection(selectedItem.Id, selectedItem.FirstName + " " + selectedItem.LastName);
                selectedIndex = -1;
                SearchText = string.Empty;
                Options = [];
            }
            else if (e.Key == "Enter")
            {
                await OnTextSearch.InvokeAsync(SearchText);
                selectedIndex = -1;
                SearchText = string.Empty;
                Options = [];
            }

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                selectedIndex = -1;
            }
        }
        catch (Exception)
        {

        }
    }

    private async Task ScrollToSelectedOption()
    {
        await _jsRuntime.InvokeVoidAsync("scrollToOption", optionContainerRef, selectedIndex);
    }

    private async Task OnEnterPress(KeyboardEventArgs  e)
    {
        if (e.Key == "Enter")
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return;

            await OnSelected.InvokeAsync((0, SearchText));
            SearchText = string.Empty;
            Options = [];
        }
    }

    private async Task OnSelection(int id, string description)
    {
        await OnSelected.InvokeAsync((id, description));
        SearchText = null;
        Options = [];
    }
}