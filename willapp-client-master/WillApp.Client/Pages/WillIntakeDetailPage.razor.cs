using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

[Authorize]
public sealed partial class WillIntakeDetailPage
{
    [Inject] private IWillIntakeRestService _willIntakeRestService { get; set; } = null!;
    [Inject] private INavigatorService _navigator { get; set; } = null!;

    [Parameter] public int IntakeId { get; set; }

    private WillIntakeResponse? Intake { get; set; }
    private string? LoadError { get; set; }
    private bool IsReopening { get; set; }

    protected override async Task OnInitializedAsync()
    {
        LoadingHandler.StartLoading();

        try
        {
            Intake = await _willIntakeRestService.Get(IntakeId);
        }
        catch
        {
            LoadError = "Unable to load this will intake record.";
        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task OnReopenClicked()
    {
        if (IsReopening || Intake is null)
        {
            return;
        }

        IsReopening = true;
        LoadingHandler.StartLoading();

        try
        {
            var response = await _willIntakeRestService.Reopen(IntakeId);

            if (response.IsSuccessStatusCode)
            {
                _navigator.GoToWillIntake(IntakeId);
            }
            else
            {
                LoadError = "Unable to reopen this intake. Please try again.";
            }
        }
        catch
        {
            LoadError = "Unable to reopen this intake at this time.";
        }
        finally
        {
            IsReopening = false;
            LoadingHandler.StopLoading();
        }
    }

    private void GoBackToList() => _navigator.GoToWillIntakeList();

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

    private static string MaskIdNumber(string? idNumber)
    {
        if (string.IsNullOrWhiteSpace(idNumber))
        {
            return string.Empty;
        }

        return idNumber.Length <= 4
            ? idNumber
            : new string('*', idNumber.Length - 4) + idNumber[^4..];
    }
}
