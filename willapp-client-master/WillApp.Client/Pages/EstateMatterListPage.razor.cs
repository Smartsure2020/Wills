using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

[Authorize]
public sealed partial class EstateMatterListPage
{
    [Inject] private IEstateMatterRestService _estateMatterRestService { get; set; } = null!;
    [Inject] private INavigatorService _navigator { get; set; } = null!;

    private List<EstateMatterListItem> Items { get; set; } = [];
    private bool _hasLoaded;
    private string? _loadError;

    private int? _newCustomerId;
    private string _newMatterReference = string.Empty;
    private bool _isCreating;
    private string? _createError;
    private string? _duplicateWarning;

    protected override async Task OnInitializedAsync() => await LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            LoadingHandler.StartLoading();
            _loadError = null;
            Items = await _estateMatterRestService.List();
        }
        catch
        {
            _loadError = "Estate Matters could not be loaded from the API.";
        }
        finally
        {
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }

    private async Task CreateMatter(bool confirmDuplicate)
    {
        if (_isCreating || _newCustomerId is null or <= 0)
        {
            _createError = "Please supply a valid Customer Id.";
            return;
        }

        _isCreating = true;
        _createError = null;
        _duplicateWarning = null;
        LoadingHandler.StartLoading();

        try
        {
            var response = await _estateMatterRestService.Create(new EstateMatterCreateRequest
            {
                CustomerId = _newCustomerId.Value,
                MatterReference = _newMatterReference,
                ConfirmDuplicate = confirmDuplicate
            });

            if (response.IsSuccessStatusCode)
            {
                _navigator.GoToEstateMatterDetail(response.Content);
                return;
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                _duplicateWarning = "An open Estate Matter already exists for this customer.";
            }
            else
            {
                _createError = "Unable to create the Estate Matter. Please check the Customer Id and try again.";
            }
        }
        catch
        {
            _createError = "Unable to reach the API to create this Estate Matter.";
        }
        finally
        {
            _isCreating = false;
            LoadingHandler.StopLoading();
        }
    }

    private static string ProgressLabel(decimal? percent)
        => percent is null ? "No applicable steps yet" : $"{percent.Value:0.#}%";

    private static string StatusBadgeClass(EstateMatterStatus status) => status switch
    {
        EstateMatterStatus.Open => "status-badge status-badge-review",
        EstateMatterStatus.Closed => "status-badge status-badge-submitted",
        _ => "status-badge"
    };
}
