namespace WillApp.Client.Core.Models;

// Mirrors WillApp.Server/Calculator/EstateCalculatorInput.cs PlanCode enum exactly.
// Do not reorder -- ordinal values are persisted / transmitted to the server.
public enum PlanCode
{
    Coreplan = 0,
    FeeplanClassic = 1,
    Bronze = 2,
    Silver = 3,
    Gold = 4,
    Platinum = 5,
    Diamond = 6,
    Unlimited = 7
}

// Mirrors WillApp.Server/Calculator/EstateCalculatorInput.cs property-for-property.
// Defaults are the workbook's blank-input state: all bools false (not selected),
// all numerics zero, Plan defaults to Coreplan.
public sealed class EstateCalculatorInput
{
    public PlanCode Plan { get; set; } = PlanCode.Coreplan;
    public bool CreditorGazetteAdvert { get; set; }
    public bool CreditorNewspaperAdvert { get; set; }
    public bool LdGazetteAdvert { get; set; }
    public bool LdNewspaperAdvert { get; set; }
    public bool MasterFeeMiddleBand { get; set; }
    public decimal EstateValue { get; set; }
    public int VehicleCount { get; set; }
    public bool LicenceDiskRenewals { get; set; }
    public bool NatisDuplicate { get; set; }
    public bool VehicleValuations { get; set; }
    public bool RunFirearmReport { get; set; }
    public int FirearmStorageMonths { get; set; }
    public int PropertyCount { get; set; }
    public decimal TotalPropertyValue { get; set; }
    public decimal TotalOutstandingBond { get; set; }
    public bool Conveyancing { get; set; }
    public bool AttorneyDisbursements { get; set; }
    public bool RatesAndTaxClearances { get; set; }
    public bool LevyClearances { get; set; }
    public bool PropertyValuation { get; set; }
    public bool BondCancellationFees { get; set; }
    public int BusinessCount { get; set; }
    public bool BusinessValuation { get; set; }
    public bool ProvisionalTaxPractitioner { get; set; }
    public bool CellphoneProvision { get; set; }
    public bool MultichoiceProvision { get; set; }
    public bool ProvisionalIncomeTax { get; set; }
    public bool MedicalAidProvision { get; set; }
    public bool BespokeExecutorServices { get; set; }
    public bool OtherProvisions { get; set; }
    public decimal TrustCapital { get; set; }
    public decimal TrustTermYears { get; set; }
    public bool TrustSelected { get; set; }
    public decimal HomeLoans { get; set; }
    public decimal CarFinancing { get; set; }
    public decimal ShortTermLoans { get; set; }
    public decimal CreditCard { get; set; }
    public decimal ClothingAccounts { get; set; }
    public decimal EstateDuty { get; set; }
    public decimal CapitalGainsTax { get; set; }
    public bool EopLight { get; set; }
    public bool EopClassic { get; set; }
    public bool EopPremium { get; set; }
    public decimal ExistingLifeCover { get; set; }
}

// Mirrors WillApp.Server/Calculator/EstateCalculatorOutput.cs property-for-property.
public sealed class EstateCalculatorOutput
{
    public decimal ExecutorRemuneration_F16 { get; set; }
    public decimal Conveyancing_F30 { get; set; }
    public decimal TrustAdminFees_F50 { get; set; }
    public decimal TotalFees_F63 { get; set; }

    public decimal CreditorGazetteAdvert_G6 { get; set; }
    public decimal CreditorNewspaperAdvert_G7 { get; set; }
    public decimal LdGazetteAdvert_G9 { get; set; }
    public decimal LdNewspaperAdvert_G10 { get; set; }
    public decimal MasterFeeMiddleBand_G13 { get; set; }
    public decimal MasterFeeHighBand_G14 { get; set; }
    public decimal LicenceDiskRenewals_G19 { get; set; }
    public decimal NatisDuplicate_G20 { get; set; }
    public decimal VehicleValuations_G21 { get; set; }
    public decimal FirearmReport_G24 { get; set; }
    public decimal FirearmStorage_G25 { get; set; }
    public decimal AttorneyDisbursements_G31 { get; set; }
    public decimal RatesAndTaxClearances_G32 { get; set; }
    public decimal LevyClearances_G33 { get; set; }
    public decimal PropertyValuation_G34 { get; set; }
    public decimal BondCancellationFees_G35 { get; set; }
    public decimal BusinessValuation_G38 { get; set; }
    public decimal ProvisionalTaxPractitioner_G40 { get; set; }
    public decimal BespokeExecutorServices_G45 { get; set; }
    public decimal OtherProvisions_G46 { get; set; }
    public decimal TotalDisbursements_G63 { get; set; }

    public decimal CellphoneProvision_H41 { get; set; }
    public decimal MultichoiceProvision_H42 { get; set; }
    public decimal ProvisionalIncomeTax_H43 { get; set; }
    public decimal MedicalAidProvision_H44 { get; set; }
    public decimal OutstandingBond_H52 { get; set; }
    public decimal HomeLoans_H53 { get; set; }
    public decimal CarFinancing_H54 { get; set; }
    public decimal ShortTermLoans_H55 { get; set; }
    public decimal CreditCard_H56 { get; set; }
    public decimal ClothingAccounts_H57 { get; set; }
    public decimal EstateDuty_H59 { get; set; }
    public decimal CapitalGainsTax_H60 { get; set; }
    public decimal TotalCashLiability_H63 { get; set; }

    public decimal PlanMib_J4 { get; set; }
    public decimal PlanEop_K4 { get; set; }
    public decimal PlanGap_L4 { get; set; }
    public decimal WhatINeedFees_J5 { get; set; }
    public decimal WhatINeedDisbursements_K5 { get; set; }
    public decimal MibDifference_J6 { get; set; }
    public decimal EopDifference_K6 { get; set; }
    public decimal EopLightValue_K7 { get; set; }
    public decimal EopClassicValue_K8 { get; set; }
    public decimal EopPremiumValue_K9 { get; set; }
    public decimal EopExtendersTotal_K10 { get; set; }
    public decimal WhatINeedEop_K11 { get; set; }
    public decimal TotalEopCapacity_K12 { get; set; }
    public decimal EopSurplusShortfall_K13 { get; set; }

    public decimal LifeCoverNeed_J17 { get; set; }
    public decimal LifeCoverDifference_J19 { get; set; }

    public string RulesetCode { get; set; } = string.Empty;
    public int RulesetVersion { get; set; }
    public string WorkbookSha256 { get; set; } = string.Empty;
}

public sealed class EstateCalculatorSaveRequest
{
    public EstateCalculatorInput Input { get; set; } = new();
    public int? CustomerId { get; set; }
    public int? EstateMatterId { get; set; }
    public string? Label { get; set; }
}

public sealed class EstateCalculatorSnapshotResponse
{
    public long Id { get; set; }
    public int RulesetId { get; set; }
    public string RulesetCode { get; set; } = string.Empty;
    public int RulesetVersion { get; set; }
    public int? CustomerId { get; set; }
    public int? EstateMatterId { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string? Label { get; set; }
    public EstateCalculatorInput Input { get; set; } = new();
    public EstateCalculatorOutput Output { get; set; } = new();
}

public sealed class EstateCalculatorSnapshotListItem
{
    public long Id { get; set; }
    public int? CustomerId { get; set; }
    public int? EstateMatterId { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string? Label { get; set; }
    public decimal TotalFees { get; set; }
    public decimal TotalDisbursements { get; set; }
    public decimal LifeCoverNeed { get; set; }
}
