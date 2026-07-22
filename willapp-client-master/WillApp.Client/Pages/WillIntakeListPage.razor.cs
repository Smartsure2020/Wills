using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

[Authorize]
public sealed partial class WillIntakeListPage
{
    [Inject] private IWillIntakeRestService _willIntakeRestService { get; set; } = null!;
    [Inject] private INavigatorService _navigator { get; set; } = null!;

    private List<WillIntakeListItem> Items { get; set; } = [];
    private bool _hasLoaded;
    private string? _loadError;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();
            _loadError = null;
            Items = await _willIntakeRestService.List();
        }
        catch
        {
            _loadError = "Will intakes could not be loaded from the API.";
        }
        finally
        {
            _hasLoaded = true;
            LoadingHandler.StopLoading();
        }
    }

    private void OnOpen(WillIntakeListItem item)
    {
        if (item.IntakeStatus == IntakeStatus.Submitted)
        {
            _navigator.GoToWillIntakeDetail(item.Id);
        }
        else
        {
            _navigator.GoToWillIntake(item.Id);
        }
    }

    private static string StatusLabel(IntakeStatus status) => status switch
    {
        IntakeStatus.Draft => "Draft",
        IntakeStatus.ReadyForReview => "Ready for Review",
        IntakeStatus.Submitted => "Submitted",
        _ => status.ToString()
    };

    private static string StatusBadgeClass(IntakeStatus status) => status switch
    {
        IntakeStatus.Draft => "status-badge status-badge-draft",
        IntakeStatus.ReadyForReview => "status-badge status-badge-review",
        IntakeStatus.Submitted => "status-badge status-badge-submitted",
        _ => "status-badge"
    };
}
