namespace WillApp.Server.Calculator.LineItems;

// Disbursements column (Calculator!G). RECOVERY_GATE5B2C_HANDOFF/03 § Disbursements column.
// Each row is a Yes/No gate against a ruleset tariff, sometimes multiplied by a count input.
public static class DisbursementRules
{
    // Calculator!G6 = IF(E6=ChoiceName, Data!D16, 0)
    public static decimal CreditorGazetteAdvert(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.CreditorGazetteAdvert ? r.Tariff(EstateCalculatorTariffCode.GazetteAdvert) : 0m;

    // Calculator!G7 = IF(E7=ChoiceName, Data!D17, 0)
    public static decimal CreditorNewspaperAdvert(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.CreditorNewspaperAdvert ? r.Tariff(EstateCalculatorTariffCode.NewspaperAdvert) : 0m;

    // Calculator!G9 = IF(E9=ChoiceName, Data!D16, 0)
    public static decimal LdGazetteAdvert(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.LdGazetteAdvert ? r.Tariff(EstateCalculatorTariffCode.GazetteAdvert) : 0m;

    // Calculator!G10 = IF(E10=ChoiceName, Data!D17, 0)
    public static decimal LdNewspaperAdvert(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.LdNewspaperAdvert ? r.Tariff(EstateCalculatorTariffCode.NewspaperAdvert) : 0m;

    // Calculator!G13 = IF(E13=ChoiceName, Data!D23, 0)
    public static decimal MasterFeeMiddleBand(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.MasterFeeMiddleBand ? r.Tariff(EstateCalculatorTariffCode.MasterFeeMiddleBand) : 0m;

    // Calculator!G14 = MIN(MAX(((E14-400000)/100000)*200, 0), 7000). No Yes/No gate -- always
    // calculated from EstateValue, capped at 7000 (RECOVERY_GATE5B2C_HANDOFF/03 § E; quirk Q12
    // confirms E14=0 still yields exactly 0, not a negative value, because of the MAX guard).
    public static decimal MasterFeeHighBand(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
    {
        var threshold = r.Tariff(EstateCalculatorTariffCode.MasterFeeHighBandThreshold);
        var increment = r.Tariff(EstateCalculatorTariffCode.MasterFeeHighBandIncrement);
        var ratePerIncrement = r.Tariff(EstateCalculatorTariffCode.MasterFeeHighBandRatePerIncrement);
        var cap = r.Tariff(EstateCalculatorTariffCode.MasterFeeHighBandCap);

        var raw = (i.EstateValue - threshold) / increment * ratePerIncrement;
        return Math.Min(Math.Max(raw, 0m), cap);
    }

    // Calculator!G19 = IF(E19=ChoiceName, Data!D28, 0) * E18
    public static decimal LicenceDiskRenewals(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => (i.LicenceDiskRenewals ? r.Tariff(EstateCalculatorTariffCode.LicenceDisk) : 0m) * i.VehicleCount;

    // Calculator!G20 = IF(E20=ChoiceName, Data!D29, 0) * E18
    public static decimal NatisDuplicate(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => (i.NatisDuplicate ? r.Tariff(EstateCalculatorTariffCode.NatisDuplicate) : 0m) * i.VehicleCount;

    // Calculator!G21 = IF(E21=ChoiceName, Data!D30, 0) * E18
    public static decimal VehicleValuations(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => (i.VehicleValuations ? r.Tariff(EstateCalculatorTariffCode.VehicleValuation) : 0m) * i.VehicleCount;

    // Calculator!G24 = IF(E24=ChoiceName, Data!D32, 0)
    public static decimal FirearmReport(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.RunFirearmReport ? r.Tariff(EstateCalculatorTariffCode.FirearmReport) : 0m;

    // Calculator!G25 = E25*Data!D33
    public static decimal FirearmStorage(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.FirearmStorageMonths * r.Tariff(EstateCalculatorTariffCode.FirearmStorageMonthly);

    // Calculator!G31 = IF(E31=ChoiceName, Data!D36, 0) * E27
    public static decimal AttorneyDisbursements(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => (i.AttorneyDisbursements ? r.Tariff(EstateCalculatorTariffCode.AttorneyDisbursements) : 0m) * i.PropertyCount;

    // Calculator!G32 = IF(E32=ChoiceName, Data!D37, 0); Data!D37 = (Calculator!E28*0.38%)*4
    public static decimal RatesAndTaxClearances(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.RatesAndTaxClearances
            ? i.TotalPropertyValue * r.Tariff(EstateCalculatorTariffCode.RatesAndTaxClearancePercent) * 4m
            : 0m;

    // Calculator!G33 = IF(E33=ChoiceName, Data!D38, 0); Data!D38 = (Calculator!E28*0.15%)*4
    public static decimal LevyClearances(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.LevyClearances
            ? i.TotalPropertyValue * r.Tariff(EstateCalculatorTariffCode.LevyClearancePercent) * 4m
            : 0m;

    // Calculator!G34 = IF(E34=ChoiceName, Data!D39, 0) * E27
    public static decimal PropertyValuation(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => (i.PropertyValuation ? r.Tariff(EstateCalculatorTariffCode.PropertyValuation) : 0m) * i.PropertyCount;

    // Calculator!G35 = IF(E35=ChoiceName, Data!D40, 0); Data!D40 = Calculator!E29*0.5%
    public static decimal BondCancellationFees(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.BondCancellationFees
            ? i.TotalOutstandingBond * r.Tariff(EstateCalculatorTariffCode.BondCancellationPercent)
            : 0m;

    // Calculator!G38 = IF(E38=ChoiceName, Data!D42, 0) * E37
    public static decimal BusinessValuation(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => (i.BusinessValuation ? r.Tariff(EstateCalculatorTariffCode.BusinessValuation) : 0m) * i.BusinessCount;

    // Calculator!G40 = IF(E40=ChoiceName, Data!D44, 0)
    public static decimal ProvisionalTaxPractitioner(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.ProvisionalTaxPractitioner ? r.Tariff(EstateCalculatorTariffCode.ProvisionalTaxPractitioner) : 0m;

    // Calculator!G45 = IF(E45=ChoiceName, Data!D49, 0)
    public static decimal BespokeExecutorServices(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.BespokeExecutorServices ? r.Tariff(EstateCalculatorTariffCode.BespokeExecutorServices) : 0m;

    // Calculator!G46 = IF(E46=ChoiceName, Data!D50, 0)
    public static decimal OtherProvisions(EstateCalculatorInput i, EstateCalculatorRulesetSnapshot r)
        => i.OtherProvisions ? r.Tariff(EstateCalculatorTariffCode.OtherProvisions) : 0m;

    // Calculator!G63 (manifest #27 VISIBLE_OUTPUT) =
    //   SUM(G6:G7)+SUM(G9:G10)+SUM(G13:G14)+SUM(G19:G21)+SUM(G24:G25)+SUM(G31:G35)+G38+G40+G45+G46
    // Mathematically identical to K5 but shaped differently (quirk Q6) -- preserved as two
    // separate visible cells rather than unified.
    public static decimal TotalDisbursements(
        decimal g6, decimal g7, decimal g9, decimal g10,
        decimal g13, decimal g14,
        decimal g19, decimal g20, decimal g21,
        decimal g24, decimal g25,
        decimal g31, decimal g32, decimal g33, decimal g34, decimal g35,
        decimal g38, decimal g40, decimal g45, decimal g46)
        => (g6 + g7) + (g9 + g10) + (g13 + g14) + (g19 + g20 + g21) + (g24 + g25)
           + (g31 + g32 + g33 + g34 + g35) + g38 + g40 + g45 + g46;
}
