using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Handlers;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Pages;

[Authorize]
public sealed partial class EstateCalculatorPage
{
    [Inject] private IEstateCalculatorRestService _estateCalculatorRestService { get; set; } = null!;

    [Parameter, SupplyParameterFromQuery] public int? CustomerId { get; set; }
    [Parameter, SupplyParameterFromQuery] public int? EstateMatterId { get; set; }

    private EstateCalculatorInput Input { get; set; } = new();
    private EstateCalculatorOutput? Output { get; set; }
    private string? CalculateError { get; set; }
    private bool _isCalculating;

    private string _saveLabel = string.Empty;
    private bool _isSaving;
    private string? SaveError { get; set; }
    private long? SavedSnapshotId { get; set; }

    private bool CanSave => CustomerId is > 0 || EstateMatterId is > 0;

    private async Task Calculate()
    {
        if (_isCalculating)
        {
            return;
        }

        _isCalculating = true;
        CalculateError = null;
        SaveError = null;
        SavedSnapshotId = null;
        LoadingHandler.StartLoading();

        try
        {
            Output = await _estateCalculatorRestService.Calculate(Input);
        }
        catch
        {
            Output = null;
            CalculateError = "Unable to calculate estate fees from the API. Check your inputs and try again.";
        }
        finally
        {
            _isCalculating = false;
            LoadingHandler.StopLoading();
        }
    }

    private async Task Save()
    {
        if (_isSaving || !CanSave || Output is null)
        {
            return;
        }

        _isSaving = true;
        SaveError = null;
        SavedSnapshotId = null;
        LoadingHandler.StartLoading();

        try
        {
            var response = await _estateCalculatorRestService.Save(new EstateCalculatorSaveRequest
            {
                Input = Input,
                CustomerId = CustomerId,
                EstateMatterId = EstateMatterId,
                Label = string.IsNullOrWhiteSpace(_saveLabel) ? null : _saveLabel
            });

            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                SavedSnapshotId = response.Content.Id;
            }
            else
            {
                SaveError = "Unable to save this calculation. Please try again.";
            }
        }
        catch
        {
            SaveError = "Unable to reach the API to save this calculation.";
        }
        finally
        {
            _isSaving = false;
            LoadingHandler.StopLoading();
        }
    }

    private static string FormatCurrency(decimal value) => "R" + value.ToString("N2");

    private string FormatMib(decimal planMib) =>
        Input.Plan == PlanCode.Unlimited ? "Unlimited" : FormatCurrency(planMib);
}
