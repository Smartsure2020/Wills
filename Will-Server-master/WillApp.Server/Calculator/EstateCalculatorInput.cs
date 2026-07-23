namespace WillApp.Server.Calculator;

// Mirrors RECOVERY_GATE5B2C_HANDOFF/04_INPUT_OUTPUT_CONTRACT.md 1:1. Every property is commented
// with the workbook input cell it drives. Numeric inputs default to 0m (blank == 0 in Excel);
// Yes/No inputs are plain bool (missing/blank/"No" all canonicalize to false before this DTO is
// built -- see EstateCalculatorController). Calculator!E52 (outstanding bond mirror) and
// Calculator!E16 (estate value alias) are NOT input properties -- both are computed, not entered
// (RECOVERY_GATE5B2C_HANDOFF/05 quirks Q5, Q7).
public sealed record EstateCalculatorInput(
    PlanCode Plan,                          // Calculator!C4

    bool CreditorGazetteAdvert,             // E6
    bool CreditorNewspaperAdvert,           // E7
    bool LdGazetteAdvert,                   // E9
    bool LdNewspaperAdvert,                 // E10

    bool MasterFeeMiddleBand,               // E13
    decimal EstateValue,                    // E14 (also drives F16 via the E16 alias)

    int VehicleCount,                       // E18
    bool LicenceDiskRenewals,               // E19
    bool NatisDuplicate,                    // E20
    bool VehicleValuations,                 // E21

    bool RunFirearmReport,                  // E24
    int FirearmStorageMonths,               // E25

    int PropertyCount,                      // E27
    decimal TotalPropertyValue,             // E28
    decimal TotalOutstandingBond,           // E29
    bool Conveyancing,                      // E30
    bool AttorneyDisbursements,             // E31
    bool RatesAndTaxClearances,             // E32
    bool LevyClearances,                    // E33
    bool PropertyValuation,                 // E34
    bool BondCancellationFees,              // E35

    int BusinessCount,                      // E37
    bool BusinessValuation,                 // E38

    bool ProvisionalTaxPractitioner,        // E40
    bool CellphoneProvision,                // E41
    bool MultichoiceProvision,              // E42
    bool ProvisionalIncomeTax,              // E43
    bool MedicalAidProvision,               // E44
    bool BespokeExecutorServices,           // E45
    bool OtherProvisions,                   // E46

    decimal TrustCapital,                   // E48
    decimal TrustTermYears,                 // E49
    bool TrustSelected,                     // E50

    decimal HomeLoans,                      // E53
    decimal CarFinancing,                   // E54
    decimal ShortTermLoans,                 // E55
    decimal CreditCard,                     // E56
    decimal ClothingAccounts,               // E57

    decimal EstateDuty,                     // E59 (manual; never calculated)
    decimal CapitalGainsTax,                // E60 (manual; never calculated)

    bool EopLight,                          // J7
    bool EopClassic,                        // J8
    bool EopPremium,                        // J9

    decimal ExistingLifeCover               // J18
);
