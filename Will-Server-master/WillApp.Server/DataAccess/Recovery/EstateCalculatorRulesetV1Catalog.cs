using WillApp.Server.Calculator;

namespace WillApp.Server.DataAccess.Recovery;

// Single source of truth for the Gate 5B2C ruleset (Estate Fees Calculator - Presenting Tool.xlsx,
// SHA-256 daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df). Every value here was
// extracted directly from the authoritative workbook's Data sheet via Excel COM against a
// read-only temp copy (never the source file) -- see RECOVERY_GATE5B2C_HANDOFF/02 and 03 for the
// formula manifest and dependency graph these numbers back. RecoveryDatabaseBootstrap seeds the
// database from this catalog; EstateCalculatorRulesetV1Tests builds an in-memory
// EstateCalculatorRulesetSnapshot straight from it so the engine can be tested without a database.
// Immutable once shipped -- a future workbook correction is a new (Code, Version) row, never an
// edit to these values (mirrors the ChecklistTemplateGuard convention from Gate 5B2B).
public static class EstateCalculatorRulesetV1Catalog
{
    public const string RulesetCode = "ESTATE_FEE_V1";
    public const int RulesetVersion = 1;
    public const string Title = "Estate Fees Calculator - Presenting Tool (V1)";
    public const string WorkbookFilename = "Estate Fees Calculator - Presenting Tool.xlsx";
    public const string WorkbookSha256 = "daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df";

    // Data!D51. Divided by 100 downstream inside TrustRules (I51 = E51*D51/100) -- stored here
    // exactly as the workbook stores it (0.82, not 0.0082).
    public const decimal TrustAdminFeePercent = 0.82m;

    // Data!I50. Genuinely negative -- do not "correct" the sign (RECOVERY_GATE5B2C_HANDOFF/05
    // quirk Q3). Full double precision as captured by openpyxl in the formula manifest.
    public const decimal TrustDiscountRate = -0.021143604168843876m;

    public static readonly IReadOnlyList<(string Code, string Label, string SourceCell, decimal Amount)> Tariffs =
    [
        (EstateCalculatorTariffCode.GazetteAdvert, "Government Gazette advert", "Data!D16", 40m),
        (EstateCalculatorTariffCode.NewspaperAdvert, "Newspaper advert", "Data!D17", 450m),
        (EstateCalculatorTariffCode.MasterFeeMiddleBand, "Master fee R250k-R400k band", "Data!D23", 600m),
        (EstateCalculatorTariffCode.MasterFeeHighBandThreshold, "Master fee high-band threshold", "Calculator!G14 (formula literal)", 400000m),
        (EstateCalculatorTariffCode.MasterFeeHighBandIncrement, "Master fee high-band increment size", "Calculator!G14 (formula literal)", 100000m),
        (EstateCalculatorTariffCode.MasterFeeHighBandRatePerIncrement, "Master fee high-band rate per increment", "Calculator!G14 (formula literal)", 200m),
        (EstateCalculatorTariffCode.MasterFeeHighBandCap, "Master fee high-band cap", "Calculator!G14 (formula literal)", 7000m),
        (EstateCalculatorTariffCode.ExecutorRemunerationPercent, "Executor remuneration percent", "Calculator!F16 (formula literal 4.025%)", 0.04025m),
        (EstateCalculatorTariffCode.LicenceDisk, "Vehicle licence disk renewal", "Data!D28", 450m),
        (EstateCalculatorTariffCode.NatisDuplicate, "NATIS duplicate", "Data!D29", 2500m),
        (EstateCalculatorTariffCode.VehicleValuation, "Vehicle valuation", "Data!D30", 1350m),
        (EstateCalculatorTariffCode.FirearmReport, "Firearm report", "Data!D32", 120m),
        (EstateCalculatorTariffCode.FirearmStorageMonthly, "Firearm storage per month", "Data!D33", 1000m),
        (EstateCalculatorTariffCode.AttorneyDisbursements, "Attorney disbursements per property", "Data!D36", 15000m),
        (EstateCalculatorTariffCode.RatesAndTaxClearancePercent, "Rates and tax clearance percent", "Data!D37 (formula literal 0.38%)", 0.0038m),
        (EstateCalculatorTariffCode.LevyClearancePercent, "Levy clearance percent", "Data!D38 (formula literal 0.15%)", 0.0015m),
        (EstateCalculatorTariffCode.PropertyValuation, "Property valuation per property", "Data!D39", 1350m),
        (EstateCalculatorTariffCode.BondCancellationPercent, "Bond cancellation percent", "Data!D40 (formula literal 0.5%)", 0.005m),
        (EstateCalculatorTariffCode.BusinessValuation, "Business valuation per business", "Data!D42", 4025m),
        (EstateCalculatorTariffCode.ProvisionalTaxPractitioner, "Provisional tax practitioner fees", "Data!D44", 2500m),
        (EstateCalculatorTariffCode.CellphoneProvision, "Cellphone provision", "Data!D45", 1000m),
        (EstateCalculatorTariffCode.MultichoiceProvision, "Multichoice (DSTV) provision", "Data!D46", 1000m),
        (EstateCalculatorTariffCode.MedicalAidProvision, "Medical Aid provision", "Data!D47", 8000m),
        (EstateCalculatorTariffCode.ProvisionalIncomeTax, "Provisional income tax", "Data!D48", 5000m),
        (EstateCalculatorTariffCode.BespokeExecutorServices, "Bespoke executor services", "Data!D49", 115m),
        (EstateCalculatorTariffCode.OtherProvisions, "Other provisions", "Data!D50", 5000m),
        (EstateCalculatorTariffCode.EopLight, "EOP Light extender", "Data!D53", 53863m),
        (EstateCalculatorTariffCode.EopClassic, "EOP Classic extender", "Data!D54 (NOT the adjacent E54=107726)", 107724m),
        (EstateCalculatorTariffCode.EopPremium, "EOP Premium extender", "Data!D55", 215452m),
        (EstateCalculatorTariffCode.FeeplanClassicMibPercent, "Feeplan Classic MIB percent of current need", "Data!D6 (formula literal 90%, live = Calculator!J5*90%)", 0.90m),
    ];

    // Data!C5:G12. Mib is null only for Feeplan Classic -- Data!D6 is a live formula, computed
    // at runtime from the fee total instead of read as a stored value (quirk Q17). Ilb (column
    // index 3 in the workbook's VLOOKUP range) is retained here for ruleset completeness but the
    // response DTO never surfaces it (quirk Q13).
    public static readonly IReadOnlyList<(PlanCode Plan, decimal? Mib, decimal Ilb, decimal Eop, decimal Gap, string SourceRow)> Plans =
    [
        (PlanCode.Coreplan, 0m, 0m, 0m, 0m, "Data!C5:G5"),
        (PlanCode.FeeplanClassic, null, 0m, 0m, 0m, "Data!C6:G6 (MIB is Data!D6, a live formula)"),
        (PlanCode.Bronze, 149620m, 17954m, 9576m, 0m, "Data!C7:G7"),
        (PlanCode.Silver, 299240m, 39559m, 35909m, 0m, "Data!C8:G8"),
        (PlanCode.Gold, 897719m, 90421m, 35909m, 565136m, "Data!C9:G9"),
        (PlanCode.Platinum, 1795437m, 124329m, 35909m, 1130272m, "Data!C10:G10"),
        (PlanCode.Diamond, 3590874m, 152586m, 35909m, 1695408m, "Data!C11:G11"),
        // Data!D12 = 9E+21 (Excel scientific notation). decimal-representable but multiplication
        // hazardous (quirk Q4) -- never reduce this to a smaller "safe" number.
        (PlanCode.Unlimited, 9000000000000000000000m, 152586m, 35909m, 1695408m, "Data!C12:G12"),
    ];

    // Data!F82:I86 (named range "Conveyance"), sorted ascending by lower bound. Band 0's
    // IncrementFee/IncrementValue are null because Data!H82/I82 are blank in the workbook -- the
    // conveyancing formula's IF(E28 < Data!F83, Data!G82, ...) guard means band 0's increment
    // columns are never read (quirk Q10).
    public static readonly IReadOnlyList<ConveyanceBand> ConveyanceBands =
    [
        new ConveyanceBand(0, 0m, 5710m, null, null),
        new ConveyanceBand(1, 100000m, 5710m, 910m, 50000m),
        new ConveyanceBand(2, 500000m, 12990m, 1760m, 100000m),
        new ConveyanceBand(3, 1000000m, 21790m, 1760m, 200000m),
        new ConveyanceBand(4, 5000000m, 56990m, 4440m, 1000000m),
    ];

    public static EstateCalculatorRulesetSnapshot ToSnapshot() => new(
        Code: RulesetCode,
        Version: RulesetVersion,
        WorkbookSha256: WorkbookSha256,
        Tariffs: Tariffs.ToDictionary(t => t.Code, t => t.Amount),
        Plans: Plans.ToDictionary(p => p.Plan, p => new EstateCalculatorPlanValues(p.Mib, p.Ilb, p.Eop, p.Gap)),
        ConveyanceBands: ConveyanceBands,
        TrustAdminFeePercent: TrustAdminFeePercent,
        TrustDiscountRate: TrustDiscountRate);
}
