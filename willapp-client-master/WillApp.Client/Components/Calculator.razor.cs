using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Http.Contracts.Responses;

namespace WillApp.Client.Components;

public sealed partial class Calculator : ComponentBase
{
    [Inject] private ICustomerRestService _customerRestService { get; set; }
    [Inject] private IToastService _toastService { get; set; }

    [Parameter] public int CustomerId { get; set; }
    [Parameter] public EventCallback OnSaveComplete { get; set; }

    private int _termsOfTrust = 10;
    private int _propValue = 0;
    private int _investValue = 0;
    private int _vehicleValue = 0;
    private int _creditalue = 0;
    private decimal _totalEstateValue = 0m;
    private decimal _totalPropertyValue = 0m;
    private decimal _totalExecutorValue = 0m;
    private decimal _totalConveyanceValue = 0m;
    private decimal _totalFeesValue = 0m;
    private decimal _totalValue = 0m;

    private CalculationItemResponse CalculationItem { get; set; } = new();
    private string? _loadError;
    private bool _showCustomerSelection;
    private string _selectedCustomer = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            _loadError = null;
            await HandleCalculationItems();
        }
        catch (Exception e)
        {
            _loadError = "Calculator data could not be loaded from the local recovery API.";
        }
    }

    private void OnSearchSelected((int id, string description) values)
    {
        CustomerId = values.id;
        _selectedCustomer = values.description;

        foreach (var item in CalculationItem.InvestmentItems)
        {
            item.CustomerId = values.id;
        }
        foreach (var item in CalculationItem.PropertyItems)
        {
            item.CustomerId = values.id;
        }
        foreach (var item in CalculationItem.CreditItems)
        {
            item.CustomerId = values.id;
        }
        foreach (var item in CalculationItem.VehicleItems)
        {
            item.CustomerId = values.id;
        }
    }

    private async Task HandleCalculationItems()
    {
        if (CustomerId != 0)
        {
            CalculationItem = await _customerRestService.GetCalculations(CustomerId);
        }

        if (CalculationItem.PropertyItems.Count < 5)
        {
            int val = 5 - CalculationItem.PropertyItems.Count;

            for (int i = 0; i < val; i++)
            {
                CalculationItem.PropertyItems.Add(new CalculationItem()
                {
                    CustomerId = CustomerId,
                    CalculationItemTypeId = 1,
                });
            }
        }

        if (CalculationItem.VehicleItems.Count < 5)
        {
            int val = 5 - CalculationItem.VehicleItems.Count;

            for (int i = 0; i < val; i++)
            {
                CalculationItem.VehicleItems.Add(new CalculationItem()
                {
                    CustomerId = CustomerId,
                    CalculationItemTypeId = 2,
                });
            }
        }

        if (CalculationItem.InvestmentItems.Count < 5)
        {
            int val = 5 - CalculationItem.InvestmentItems.Count;

            for (int i = 0; i < val; i++)
            {
                CalculationItem.InvestmentItems.Add(new CalculationItem()
                {
                    CustomerId = CustomerId,
                    CalculationItemTypeId = 3,
                });
            }
        }

        if (CalculationItem.CreditItems.Count < 5)
        {
            int val = 5 - CalculationItem.CreditItems.Count;

            for (int i = 0; i < val; i++)
            {
                CalculationItem.CreditItems.Add(new CalculationItem()
                {
                    CustomerId = CustomerId,
                    CalculationItemTypeId = 4,
                });
            }
        }

        HandleCalculations();
    }

    private void HandleCalculations()
    {
        _totalEstateValue = 0;
        _totalPropertyValue = 0;
        _totalExecutorValue = 0;
        _totalFeesValue = 0;
        _totalConveyanceValue = 0;
        _totalValue = 0;

        foreach (var item in CalculationItem.PropertyItems)
        {
            _totalPropertyValue += item.Value ?? 0m;
        }

        _totalEstateValue += _totalPropertyValue;
        foreach (var item in CalculationItem.VehicleItems)
        {
            _totalEstateValue += item.Value ?? 0m;
        }

        foreach (var item in CalculationItem.InvestmentItems)
        {
            _totalEstateValue += item.Value ?? 0m;
        }

        foreach (var item in CalculationItem.CreditItems)
        {
            _totalEstateValue -= item.Value ?? 0m;
        }

        _totalExecutorValue = 0.035m * 1.15m * _totalEstateValue;
        _totalConveyanceValue = 0.025m * _totalPropertyValue * 1.15m;
        _totalFeesValue = (0.02m * _totalEstateValue) + 0.01m * _termsOfTrust * _totalEstateValue;
        _totalValue = _totalExecutorValue + _totalConveyanceValue + _totalFeesValue;
    }

    private async Task SaveCalculations()
    {
        List<CalculationItem> items = [];

        try
        {
            LoadingHandler.StartLoading();

            items.AddRange(CalculationItem.PropertyItems.Where(c => c.Value is not 0 && c.Value is not null).ToList());
            items.AddRange(CalculationItem.VehicleItems.Where(c => c.Value is not 0 && c.Value is not null).ToList());
            items.AddRange(CalculationItem.InvestmentItems.Where(c => c.Value is not 0 && c.Value is not null).ToList());
            items.AddRange(CalculationItem.CreditItems.Where(c => c.Value is not 0 && c.Value is not null).ToList());

            var response = await _customerRestService.AddCalculations(items);

            if (!response.IsSuccessStatusCode)
            {
                _toastService.ShowToast(ToastLevel.Error, "Unable to save calculations");
                return;
            }

            _toastService.ShowToast(ToastLevel.Success, "Calculations saved");
            await HandleCalculationItems();
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }
}
