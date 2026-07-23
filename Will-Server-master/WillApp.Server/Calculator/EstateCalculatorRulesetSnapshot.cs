namespace WillApp.Server.Calculator;

// A conveyancing band, sourced from Data!F82:I86 (named range "Conveyance"). IncrementFee and
// IncrementValue are null for band 0 (Data!F82) -- the workbook's F30 formula never reaches the
// VLOOKUP-based increment calculation for that band because of the IF(E28 < Data!F83, ...) guard
// (RECOVERY_GATE5B2C_HANDOFF/05 quirk Q10) -- but the row is still part of the named range.
public sealed record ConveyanceBand(
    int BandIndex,
    decimal LowerBound,
    decimal BaseFee,
    decimal? IncrementFee,
    decimal? IncrementValue);

// One plan's MIB/ILB/EOP/GAP values (Data!C5:G12, one row per plan). Mib is null for Feeplan
// Classic -- Data!D6 is a live formula (=Calculator!J5*90%), not a static value
// (RECOVERY_GATE5B2C_HANDOFF/05 quirk Q17) -- the engine computes it from the current fee total
// instead of reading a stored number. Ilb is retained for ruleset completeness but is never
// surfaced in the response DTO (RECOVERY_GATE5B2C_HANDOFF/05 quirk Q13 -- ILB is column index 3,
// deliberately skipped by the visible VLOOKUPs).
public sealed record EstateCalculatorPlanValues(
    decimal? Mib,
    decimal Ilb,
    decimal Eop,
    decimal Gap);

// Immutable, versioned snapshot of every workbook constant the engine needs. Built either from
// EstateCalculatorRulesetV1Catalog (tests, and the seed writer) or from the database rows the
// catalog seeded (the controller, on every request -- see EstateCalculatorRulesetLoader).
public sealed record EstateCalculatorRulesetSnapshot(
    string Code,
    int Version,
    string WorkbookSha256,
    IReadOnlyDictionary<string, decimal> Tariffs,
    IReadOnlyDictionary<PlanCode, EstateCalculatorPlanValues> Plans,
    IReadOnlyList<ConveyanceBand> ConveyanceBands,
    decimal TrustAdminFeePercent,
    decimal TrustDiscountRate)
{
    public decimal Tariff(string code) => Tariffs.TryGetValue(code, out var value) ? value : 0m;
}
