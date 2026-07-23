namespace WillApp.Server.Calculator;

// Stable string keys into EstateCalculatorRulesetSnapshot.Tariffs. Every code here traces to
// exactly one workbook cell or formula literal -- see EstateCalculatorRulesetV1Catalog for the
// source_cell annotation on each one.
public static class EstateCalculatorTariffCode
{
    public const string GazetteAdvert = "GAZETTE_ADVERT";
    public const string NewspaperAdvert = "NEWSPAPER_ADVERT";
    public const string MasterFeeMiddleBand = "MASTER_FEE_MIDDLE_BAND";
    public const string MasterFeeHighBandThreshold = "MASTER_FEE_HIGH_BAND_THRESHOLD";
    public const string MasterFeeHighBandIncrement = "MASTER_FEE_HIGH_BAND_INCREMENT";
    public const string MasterFeeHighBandRatePerIncrement = "MASTER_FEE_HIGH_BAND_RATE_PER_INCREMENT";
    public const string MasterFeeHighBandCap = "MASTER_FEE_HIGH_BAND_CAP";
    public const string ExecutorRemunerationPercent = "EXECUTOR_REMUNERATION_PERCENT";
    public const string LicenceDisk = "LICENCE_DISK";
    public const string NatisDuplicate = "NATIS_DUPLICATE";
    public const string VehicleValuation = "VEHICLE_VALUATION";
    public const string FirearmReport = "FIREARM_REPORT";
    public const string FirearmStorageMonthly = "FIREARM_STORAGE_MONTHLY";
    public const string AttorneyDisbursements = "ATTORNEY_DISBURSEMENTS";
    public const string RatesAndTaxClearancePercent = "RATES_AND_TAX_CLEARANCE_PERCENT";
    public const string LevyClearancePercent = "LEVY_CLEARANCE_PERCENT";
    public const string PropertyValuation = "PROPERTY_VALUATION";
    public const string BondCancellationPercent = "BOND_CANCELLATION_PERCENT";
    public const string BusinessValuation = "BUSINESS_VALUATION";
    public const string ProvisionalTaxPractitioner = "PROVISIONAL_TAX_PRACTITIONER";
    public const string CellphoneProvision = "CELLPHONE_PROVISION";
    public const string MultichoiceProvision = "MULTICHOICE_PROVISION";
    public const string MedicalAidProvision = "MEDICAL_AID_PROVISION";
    public const string ProvisionalIncomeTax = "PROVISIONAL_INCOME_TAX";
    public const string BespokeExecutorServices = "BESPOKE_EXECUTOR_SERVICES";
    public const string OtherProvisions = "OTHER_PROVISIONS";
    public const string EopLight = "EOP_LIGHT";
    public const string EopClassic = "EOP_CLASSIC";
    public const string EopPremium = "EOP_PREMIUM";
    public const string FeeplanClassicMibPercent = "FEEPLAN_CLASSIC_MIB_PERCENT";
}
