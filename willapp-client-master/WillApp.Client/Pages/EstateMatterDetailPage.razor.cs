using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

public sealed class ChecklistItemRowState
{
    public bool ShowNotApplicableInput { get; set; }
    public bool ShowReopenConfirm { get; set; }
    public string NotApplicableReasonDraft { get; set; } = string.Empty;
    public string NotesDraft { get; set; } = string.Empty;
    public string AssignedToDraft { get; set; } = string.Empty;
    public bool IsSaving { get; set; }
    public string? Error { get; set; }
    public bool HistoryExpanded { get; set; }
    public bool HistoryLoading { get; set; }
    public List<ChecklistItemHistoryResponse>? History { get; set; }
}

[Authorize]
public sealed partial class EstateMatterDetailPage
{
    [Inject] private IEstateMatterRestService _estateMatterRestService { get; set; } = null!;
    [Inject] private INavigatorService _navigator { get; set; } = null!;

    [Parameter] public int EstateMatterId { get; set; }

    private EstateMatterResponse? Matter { get; set; }
    private string? LoadError { get; set; }
    private string _statusFilter = "All";

    private readonly Dictionary<int, ChecklistItemRowState> _rowState = new();

    private IEnumerable<ChecklistItemResponse> FilteredItems => Matter is null
        ? []
        : Matter.Items.Where(i => _statusFilter switch
        {
            "ToDo" => i.Status == ChecklistItemStatus.ToDo,
            "Done" => i.Status == ChecklistItemStatus.Done,
            "NotApplicable" => i.Status == ChecklistItemStatus.NotApplicable,
            _ => true
        });

    protected override async Task OnInitializedAsync() => await LoadAsync();

    private async Task LoadAsync()
    {
        LoadingHandler.StartLoading();
        LoadError = null;

        try
        {
            Matter = await _estateMatterRestService.Get(EstateMatterId);
            foreach (var item in Matter.Items)
            {
                if (!_rowState.ContainsKey(item.Id))
                {
                    _rowState[item.Id] = new ChecklistItemRowState
                    {
                        NotesDraft = item.Notes ?? string.Empty,
                        AssignedToDraft = item.AssignedTo ?? string.Empty
                    };
                }
            }
        }
        catch
        {
            LoadError = "Unable to load this Estate Matter.";
        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private ChecklistItemRowState RowState(int itemId) => _rowState[itemId];

    private void StartMarkNotApplicable(int itemId)
    {
        var state = RowState(itemId);
        state.ShowNotApplicableInput = true;
        state.Error = null;
    }

    private void CancelMarkNotApplicable(int itemId)
    {
        var state = RowState(itemId);
        state.ShowNotApplicableInput = false;
        state.NotApplicableReasonDraft = string.Empty;
    }

    private void StartReopenConfirm(int itemId)
    {
        var state = RowState(itemId);
        state.ShowReopenConfirm = true;
        state.Error = null;
    }

    private void CancelReopenConfirm(int itemId) => RowState(itemId).ShowReopenConfirm = false;

    private async Task MarkDone(ChecklistItemResponse item) => await Transition(item, ChecklistItemStatus.Done, null);

    private async Task ConfirmMarkNotApplicable(ChecklistItemResponse item)
    {
        var state = RowState(item.Id);
        if (string.IsNullOrWhiteSpace(state.NotApplicableReasonDraft))
        {
            state.Error = "A reason is required to mark this step Not Applicable.";
            return;
        }

        await Transition(item, ChecklistItemStatus.NotApplicable, state.NotApplicableReasonDraft);
        state.ShowNotApplicableInput = false;
    }

    private async Task ConfirmReopenToToDo(ChecklistItemResponse item)
    {
        await Transition(item, ChecklistItemStatus.ToDo, null);
        RowState(item.Id).ShowReopenConfirm = false;
    }

    private async Task SaveNotesAndAssignment(ChecklistItemResponse item)
    {
        var state = RowState(item.Id);
        await Transition(item, item.Status, item.Status == ChecklistItemStatus.NotApplicable ? item.NotApplicableReason : null, notesOverride: state.NotesDraft, assignedToOverride: state.AssignedToDraft);
    }

    private async Task Transition(
        ChecklistItemResponse item,
        ChecklistItemStatus newStatus,
        string? notApplicableReason,
        string? notesOverride = null,
        string? assignedToOverride = null)
    {
        var state = RowState(item.Id);
        if (state.IsSaving)
        {
            return;
        }

        state.IsSaving = true;
        state.Error = null;
        LoadingHandler.StartLoading();

        try
        {
            var response = await _estateMatterRestService.TransitionItem(new ChecklistItemTransitionRequest
            {
                ChecklistInstanceItemId = item.Id,
                Status = newStatus,
                EffectiveDate = DateTime.UtcNow,
                Notes = notesOverride ?? item.Notes,
                NotApplicableReason = notApplicableReason,
                AssignedTo = assignedToOverride ?? item.AssignedTo,
                RowVersion = item.RowVersion
            });

            if (response.IsSuccessStatusCode)
            {
                await LoadAsync();
            }
            else
            {
                state.Error = "Unable to save this change. Reload and try again.";
            }
        }
        catch
        {
            state.Error = "Unable to reach the API to save this change.";
        }
        finally
        {
            state.IsSaving = false;
            LoadingHandler.StopLoading();
        }
    }

    private async Task ToggleHistory(int itemId)
    {
        var state = RowState(itemId);
        state.HistoryExpanded = !state.HistoryExpanded;

        if (state.HistoryExpanded && state.History is null)
        {
            state.HistoryLoading = true;
            try
            {
                state.History = await _estateMatterRestService.ItemHistory(itemId);
            }
            catch
            {
                state.History = [];
            }
            finally
            {
                state.HistoryLoading = false;
            }
        }
    }

    private void GoBackToList() => _navigator.GoToEstateMatterList();
    private void GoToCustomer() { if (Matter is not null) _navigator.GoToCustomerProfile(Matter.CustomerId); }

    private static string StatusColourClass(ChecklistItemStatus status) => status switch
    {
        ChecklistItemStatus.ToDo => "checklist-status checklist-status-todo",
        ChecklistItemStatus.Done => "checklist-status checklist-status-done",
        ChecklistItemStatus.NotApplicable => "checklist-status checklist-status-na",
        _ => "checklist-status"
    };

    private static string MatterStatusBadgeClass(EstateMatterStatus status) => status switch
    {
        EstateMatterStatus.Open => "status-badge status-badge-review",
        EstateMatterStatus.Closed => "status-badge status-badge-submitted",
        _ => "status-badge"
    };

    private static string ProgressLabel(decimal? percent)
        => percent is null ? "No applicable steps yet" : $"{percent.Value:0.#}% complete";
}
