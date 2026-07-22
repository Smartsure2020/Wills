using Blazored.Toast.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Models;
using WillApp.Client.Core.Services;

namespace WillApp.Client.Pages;

[Authorize]
public sealed partial class WillIntakePage
{
    [Inject] private IWillIntakeRestService _willIntakeRestService { get; set; } = null!;
    [Inject] private IDataRestService _dataRestService { get; set; } = null!;
    [Inject] private INavigatorService _navigator { get; set; } = null!;
    [Inject] private IToastService _toastService { get; set; } = null!;
    [Inject] private IJSRuntime _jsRuntime { get; set; } = null!;

    [Parameter] public int IntakeId { get; set; }

    private const int TotalSections = 8;

    private static readonly string[] SectionTitles =
    [
        "Personal Details",
        "Other Details",
        "Next of Kin",
        "Family",
        "Wishes",
        "Organ Donation",
        "Executor Nomination",
        "Review & Submit"
    ];

    private static readonly string[] Languages =
    [
        "English", "Afrikaans", "isiZulu", "isiXhosa", "Sesotho", "Setswana", "Other"
    ];

    private WillIntakeCreateRequest Request { get; set; } = new();

    private int _currentSection;
    private int? _rowVersion;
    private bool _isNew;

    private bool HasSpouse { get; set; }

    private LookupLoadState Countries { get; } = new(
        "No country options configured for this environment.",
        "Could not load country options. Retry.");
    private LookupLoadState MaritalStatuses { get; } = new(
        "No marital-status options configured for this environment.",
        "Could not load marital statuses. Retry.");

    private bool IsSaving { get; set; }
    private bool IsSubmitting { get; set; }
    private string? SubmitError { get; set; }
    private string? DraftError { get; set; }

    private WillIntakeValidationResult? ReviewValidation { get; set; }
    private bool ReviewValidationChecked { get; set; }

    protected override async Task OnInitializedAsync()
    {
        LoadingHandler.StartLoading();

        try
        {
            _isNew = IntakeId <= 0;

            Request.NextOfKin ??= new WillIntakeNextOfKinRequest();
            Request.Wishes ??= new WillIntakeWishesRequest();

            await Task.WhenAll(
                LoadLookupAsync(Countries, () => _dataRestService.GetCountries(null)),
                LoadLookupAsync(MaritalStatuses, _dataRestService.GetMaritalStatuses));

            if (!_isNew)
            {
                await LoadExistingAsync();
            }
        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task LoadExistingAsync()
    {
        try
        {
            var response = await _willIntakeRestService.Get(IntakeId);
            MapResponseToRequest(response);
        }
        catch
        {
            DraftError = "Unable to load this will intake record.";
            _toastService.ShowToast(ToastLevel.Error, DraftError);
        }
    }

    private void MapResponseToRequest(WillIntakeResponse response)
    {
        Request.Title = response.Title;
        Request.Initial = response.Initial;
        Request.FirstName = response.FirstName;
        Request.LastName = response.LastName;
        Request.MaidenName = response.MaidenName;
        Request.IDNumber = response.IDNumber;
        Request.ContactNumber = response.ContactNumber;
        Request.Email = response.Email;
        Request.CountryId = response.CountryId;
        Request.DateOfBirth = response.DateOfBirth;
        Request.Language = response.Language;
        Request.MartialStatusId = response.MartialStatusId;
        Request.IsSmoker = response.IsSmoker;
        Request.HighestEducation = response.HighestEducation;
        Request.Occupation = response.Occupation;
        Request.MonthlyIncome = response.MonthlyIncome;

        Request.NextOfKin = response.NextOfKin is null
            ? new WillIntakeNextOfKinRequest()
            : new WillIntakeNextOfKinRequest
            {
                Name = response.NextOfKin.Name,
                CellNumber = response.NextOfKin.CellNumber,
                EmailAddress = response.NextOfKin.EmailAddress,
                Relationship = response.NextOfKin.Relationship
            };

        if (response.Spouse is not null)
        {
            HasSpouse = true;
            Request.Spouse = new WillIntakeSpouseRequest
            {
                IDNumber = response.Spouse.IDNumber,
                DateOfBirth = response.Spouse.DateOfBirth,
                Title = response.Spouse.Title,
                Initial = response.Spouse.Initial,
                FirstName = response.Spouse.FirstName,
                LastName = response.Spouse.LastName,
                MaidenName = response.Spouse.MaidenName,
                ContactNumber = response.Spouse.ContactNumber,
                Email = response.Spouse.Email
            };
        }
        else
        {
            HasSpouse = false;
            Request.Spouse = null;
        }

        Request.Children = response.Children.Select(c => new WillIntakeChildRequest
        {
            DateOfBirth = c.DateOfBirth,
            Title = c.Title,
            Initial = c.Initial,
            FirstName = c.FirstName,
            LastName = c.LastName,
            MaidenName = c.MaidenName
        }).ToList();

        Request.Wishes = response.Wishes is null
            ? new WillIntakeWishesRequest()
            : new WillIntakeWishesRequest
            {
                FuneralMethod = response.Wishes.FuneralMethod,
                LivingWill = response.Wishes.LivingWill,
                Memorial = response.Wishes.Memorial
            };

        Request.RegisteredDonor = response.RegisteredDonor;
        Request.WillDonate = response.WillDonate;
        Request.ElevateExecutorNominated = response.ElevateExecutorNominated;
        Request.OtherExecutorNominated = response.OtherExecutorNominated;
        Request.OtherExecutorName = response.OtherExecutorName;
        Request.OtherExecutorRelationship = response.OtherExecutorRelationship;
        Request.RowVersion = response.RowVersion;
        _rowVersion = response.RowVersion;
    }

    private async Task LoadLookupAsync(LookupLoadState state, Func<Task<List<DropdownBase>>> loader)
    {
        state.IsLoading = true;
        state.HasLoaded = false;
        state.LoadError = null;

        try
        {
            state.Items = await loader();
            state.HasLoaded = true;
        }
        catch
        {
            state.Items = [];
            state.HasLoaded = true;
            state.LoadError = state.ErrorMessage;
        }
        finally
        {
            state.IsLoading = false;
        }
    }

    private Task RetryCountries() => LoadLookupAsync(Countries, () => _dataRestService.GetCountries(null));
    private Task RetryMaritalStatuses() => LoadLookupAsync(MaritalStatuses, _dataRestService.GetMaritalStatuses);

    private static int ParseLookupId(ChangeEventArgs args)
        => int.TryParse(args.Value?.ToString(), out var id) ? id : 0;

    private void OnCountrySelected(ChangeEventArgs args) => Request.CountryId = ParseLookupId(args);

    private void OnMaritalStatusSelected(ChangeEventArgs args)
    {
        var id = ParseLookupId(args);
        Request.MartialStatusId = id == 0 ? null : id;
    }

    // ---- Section navigation ----

    private bool IsCurrentSection(int index) => _currentSection == index;

    private async Task GoToSectionAsync(int index)
    {
        if (index == TotalSections - 1)
        {
            await RunReviewValidationAsync();
        }

        _currentSection = index;
    }

    private Task NextSectionAsync() => GoToSectionAsync(Math.Min(_currentSection + 1, TotalSections - 1));

    private void PreviousSection() => _currentSection = Math.Max(_currentSection - 1, 0);

    private async Task RunReviewValidationAsync()
    {
        ReviewValidationChecked = false;
        ReviewValidation = null;

        if (IntakeId <= 0)
        {
            // Must persist a draft before the server can validate it.
            var saved = await SaveDraftAsync(showToast: false);
            if (!saved)
            {
                return;
            }
        }

        try
        {
            var response = await _willIntakeRestService.ValidateForReview(IntakeId);
            ReviewValidation = response.Content ?? new WillIntakeValidationResult { IsValid = false, Errors = ["Validation response was empty."] };
        }
        catch
        {
            ReviewValidation = new WillIntakeValidationResult
            {
                IsValid = false,
                Errors = ["Unable to validate this intake for review. Please try again."]
            };
        }
        finally
        {
            ReviewValidationChecked = true;
        }
    }

    // ---- Spouse ----

    private void OnAddSpouse()
    {
        HasSpouse = true;
        Request.Spouse = new WillIntakeSpouseRequest();
    }

    private async Task OnRemoveSpouseAsync()
    {
        var spouse = Request.Spouse;
        var hasData = spouse is not null && (
            !string.IsNullOrWhiteSpace(spouse.FirstName) ||
            !string.IsNullOrWhiteSpace(spouse.LastName) ||
            !string.IsNullOrWhiteSpace(spouse.IDNumber));

        if (hasData && !await _jsRuntime.InvokeAsync<bool>("confirm", "Remove spouse details entered so far?"))
        {
            return;
        }

        HasSpouse = false;
        Request.Spouse = null;
    }

    // ---- Children ----

    private void AddChild() => Request.Children.Add(new WillIntakeChildRequest());

    private async Task RemoveChildAsync(WillIntakeChildRequest child)
    {
        var hasData = !string.IsNullOrWhiteSpace(child.FirstName) || !string.IsNullOrWhiteSpace(child.LastName);

        if (hasData && !await _jsRuntime.InvokeAsync<bool>("confirm", "Remove this child and its entered details?"))
        {
            return;
        }

        Request.Children.Remove(child);
    }

    // ---- ID number → date of birth ----

    private void OnIDNumberSet(ChangeEventArgs args)
        => Request.IDNumber = args.Value?.ToString() ?? string.Empty;

    private void OnIDNumberComplete()
        => Request.DateOfBirth = Request.IDNumber.ExtractDateOfBirth();

    private void OnSpouseIDNumberSet(ChangeEventArgs args)
        => Request.Spouse!.IDNumber = args.Value?.ToString() ?? string.Empty;

    private void OnSpouseIDNumberComplete()
        => Request.Spouse!.DateOfBirth = Request.Spouse!.IDNumber.ExtractDateOfBirth();

    // ---- Smoker ----

    private void OnSmokerChanged(ChangeEventArgs args) => Request.IsSmoker = args.Value?.ToString() == "1";

    // ---- Wishes ----

    private bool IsBurial => Request.Wishes?.FuneralMethod == "Burial";
    private bool IsCremation => Request.Wishes?.FuneralMethod == "Cremation";

    private void OnBurialSelected() => SetFuneralMethod("Burial");
    private void OnCremationSelected() => SetFuneralMethod("Cremation");

    private void SetFuneralMethod(string method) => Request.Wishes!.FuneralMethod = method;

    // ---- Organ donation ----

    private void SetRegisteredDonor(bool value) => Request.RegisteredDonor = value;
    private void SetWillDonate(bool value) => Request.WillDonate = value;

    // ---- Executor ----

    private void SetElevateExecutor(bool value) => Request.ElevateExecutorNominated = value;

    private void SetOtherExecutor(bool value)
    {
        Request.OtherExecutorNominated = value;

        if (!value)
        {
            Request.OtherExecutorName = null;
            Request.OtherExecutorRelationship = null;
        }
    }

    // ---- Save / Submit ----

    private async Task<bool> SaveDraftAsync(bool showToast = true)
    {
        if (IsSaving)
        {
            return false;
        }

        IsSaving = true;
        DraftError = null;

        try
        {
            Request.RowVersion = _rowVersion;

            if (IntakeId <= 0)
            {
                var response = await _willIntakeRestService.CreateDraft(Request);

                if (!response.IsSuccessStatusCode)
                {
                    DraftError = "Unable to save this draft. Please check your entries and try again.";
                    if (showToast) _toastService.ShowToast(ToastLevel.Warning, DraftError);
                    return false;
                }

                IntakeId = response.Content;
                _isNew = false;
                if (showToast) _toastService.ShowToast(ToastLevel.Success, "Draft saved");
                return true;
            }
            else
            {
                var response = await _willIntakeRestService.UpdateDraft(IntakeId, Request);

                if (!response.IsSuccessStatusCode)
                {
                    DraftError = "Unable to save this draft. Please check your entries and try again.";
                    if (showToast) _toastService.ShowToast(ToastLevel.Warning, DraftError);
                    return false;
                }

                _rowVersion = response.Content;
                Request.RowVersion = _rowVersion;
                if (showToast) _toastService.ShowToast(ToastLevel.Success, "Draft saved");
                return true;
            }
        }
        catch
        {
            DraftError = "Unable to save this draft at this time. Please try again or contact support if the problem continues.";
            if (showToast) _toastService.ShowToast(ToastLevel.Error, DraftError);
            return false;
        }
        finally
        {
            IsSaving = false;
        }
    }

    private async Task OnSaveDraftClicked()
    {
        LoadingHandler.StartLoading();
        try
        {
            await SaveDraftAsync();
        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task OnSubmitClicked()
    {
        if (IsSubmitting)
        {
            return;
        }

        if (ReviewValidation is { IsValid: false })
        {
            _toastService.ShowToast(ToastLevel.Warning, "Please resolve the outstanding validation errors before submitting.");
            return;
        }

        var confirmed = await _jsRuntime.InvokeAsync<bool>(
            "confirm",
            "Submit this will intake? Once submitted it will move out of draft status.");

        if (!confirmed)
        {
            return;
        }

        IsSubmitting = true;
        SubmitError = null;
        LoadingHandler.StartLoading();

        try
        {
            var saved = await SaveDraftAsync(showToast: false);
            if (!saved)
            {
                SubmitError = DraftError ?? "Unable to save this intake before submission.";
                return;
            }

            var response = await _willIntakeRestService.Submit(IntakeId);

            if (!response.IsSuccessStatusCode)
            {
                SubmitError = "Unable to submit this will intake. Please review the entered details and try again.";
                _toastService.ShowToast(ToastLevel.Error, SubmitError);
                return;
            }

            _toastService.ShowToast(ToastLevel.Success, "Will intake submitted successfully");
            _navigator.GoToWillIntakeDetail(IntakeId);
        }
        catch
        {
            SubmitError = "Unable to submit this will intake at this time. Please try again or contact support if the problem continues.";
            _toastService.ShowToast(ToastLevel.Error, SubmitError);
        }
        finally
        {
            IsSubmitting = false;
            LoadingHandler.StopLoading();
        }
    }

    private void GoBackToList() => _navigator.GoToWillIntakeList();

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
