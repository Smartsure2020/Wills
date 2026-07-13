using System.Globalization;

namespace WillApp.Server.Shared.Configs;

public static class CultureConfig
{
    public static void Register()
    {
        const string specificCulture = "en-ZA";
        const string currencySymbol = "R";
        const string decimalSeparator = ".";
        const int postivityPattern = 2;

        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture(specificCulture);
        CultureInfo.DefaultThreadCurrentCulture.NumberFormat.CurrencySymbol = currencySymbol;
        CultureInfo.DefaultThreadCurrentCulture.NumberFormat.CurrencyDecimalSeparator = decimalSeparator;
        CultureInfo.DefaultThreadCurrentCulture.NumberFormat.CurrencyPositivePattern = postivityPattern;

        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture(specificCulture);
        CultureInfo.DefaultThreadCurrentUICulture.NumberFormat.CurrencySymbol = currencySymbol;
        CultureInfo.DefaultThreadCurrentUICulture.NumberFormat.CurrencyDecimalSeparator = decimalSeparator;
        CultureInfo.DefaultThreadCurrentUICulture.NumberFormat.CurrencyPositivePattern = postivityPattern;
    }
}