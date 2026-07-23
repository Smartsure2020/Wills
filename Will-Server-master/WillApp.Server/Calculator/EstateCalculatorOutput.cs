namespace WillApp.Server.Calculator;

// Mirrors RECOVERY_GATE5B2C_HANDOFF/04_INPUT_OUTPUT_CONTRACT.md § Outputs 1:1. Every property is
// commented with the workbook output cell it reproduces. MedicalAidProvision_H44 is populated but
// deliberately NOT included in TotalCashLiability_H63 or LifeCoverNeed_J17 -- see
// RECOVERY_GATE5B2C_HANDOFF/05 quirk Q1. Ilb is intentionally absent -- the visible workbook never
// reads plan column index 3 (quirk Q13).
public sealed record EstateCalculatorOutput(
    // Fees
    decimal ExecutorRemuneration_F16,
    decimal Conveyancing_F30,
    decimal TrustAdminFees_F50,
    decimal TotalFees_F63,

    // Disbursements
    decimal CreditorGazetteAdvert_G6,
    decimal CreditorNewspaperAdvert_G7,
    decimal LdGazetteAdvert_G9,
    decimal LdNewspaperAdvert_G10,
    decimal MasterFeeMiddleBand_G13,
    decimal MasterFeeHighBand_G14,
    decimal LicenceDiskRenewals_G19,
    decimal NatisDuplicate_G20,
    decimal VehicleValuations_G21,
    decimal FirearmReport_G24,
    decimal FirearmStorage_G25,
    decimal AttorneyDisbursements_G31,
    decimal RatesAndTaxClearances_G32,
    decimal LevyClearances_G33,
    decimal PropertyValuation_G34,
    decimal BondCancellationFees_G35,
    decimal BusinessValuation_G38,
    decimal ProvisionalTaxPractitioner_G40,
    decimal BespokeExecutorServices_G45,
    decimal OtherProvisions_G46,
    decimal TotalDisbursements_G63,

    // Cash liability
    decimal CellphoneProvision_H41,
    decimal MultichoiceProvision_H42,
    decimal ProvisionalIncomeTax_H43,
    decimal MedicalAidProvision_H44,
    decimal OutstandingBond_H52,
    decimal HomeLoans_H53,
    decimal CarFinancing_H54,
    decimal ShortTermLoans_H55,
    decimal CreditCard_H56,
    decimal ClothingAccounts_H57,
    decimal EstateDuty_H59,
    decimal CapitalGainsTax_H60,
    decimal TotalCashLiability_H63,

    // Plan / EOP comparison
    decimal PlanMib_J4,
    decimal PlanEop_K4,
    decimal PlanGap_L4,
    decimal WhatINeedFees_J5,
    decimal WhatINeedDisbursements_K5,
    decimal MibDifference_J6,
    decimal EopDifference_K6,
    decimal EopLightValue_K7,
    decimal EopClassicValue_K8,
    decimal EopPremiumValue_K9,
    decimal EopExtendersTotal_K10,
    decimal WhatINeedEop_K11,
    decimal TotalEopCapacity_K12,
    decimal EopSurplusShortfall_K13,

    // Life cover
    decimal LifeCoverNeed_J17,
    decimal LifeCoverDifference_J19,

    // Audit metadata
    string RulesetCode,
    int RulesetVersion,
    string WorkbookSha256
);
