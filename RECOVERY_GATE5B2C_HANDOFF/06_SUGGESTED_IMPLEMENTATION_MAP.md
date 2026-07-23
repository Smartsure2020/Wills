# 06 — Suggested C# Implementation Map (for the PS session)

Non-binding recommendations for how to lay out the calculator engine, ruleset, snapshot, and
authorization pieces. The gate prompt is the authority on requirements; this file translates
the workbook manifest into a concrete C# module layout the PS session can adopt or replace.

## Namespace layout

```
WillApp.Server.Controllers.Calculator/
    EstateCalculatorController.cs               -- POST /calculator/estate/calculate
                                                   POST /calculator/estate/save
                                                   GET  /calculator/estate/{id}
                                                   GET  /calculator/estate/list
    CalculatorRoutes.cs                         -- add to EndpointProvider/RouteProvider

WillApp.Server.Calculator/
    Excel/
        ExcelCompat.cs                          -- IF/AND/SUM/MIN/MAX helpers over decimal
        ExcelVLookup.cs                         -- approximate + exact
        ExcelRoundUp.cs                         -- Excel ROUNDUP away-from-zero
        ExcelPv.cs                              -- ONE isolated double boundary, see below
    Estate/
        EstateCalculatorEngine.cs               -- pure static entry point Calculate(...)
        EstateCalculatorInput.cs                -- request DTO (see § Input DTO)
        EstateCalculatorOutput.cs               -- response DTO (see § Output DTO)
        LineItems/
            AdvertisementRules.cs               -- G6/G7/G9/G10
            MasterFeeRules.cs                   -- G13, G14
            ExecutorRemuneration.cs             -- F16
            VehicleRules.cs                     -- G19/G20/G21
            FirearmRules.cs                     -- G24/G25
            PropertyRules.cs                    -- G31..G35
            BusinessRules.cs                    -- G38
            ProvisionRules.cs                   -- G40/G45/G46/H41/H42/H43/H44
            DebtRules.cs                        -- H52..H57 (mirror of E52..E57)
            TaxRules.cs                         -- H59/H60 (manual mirror)
            ConveyancingRules.cs                -- F30, uses ExcelVLookup + ExcelRoundUp
            TrustRules.cs                       -- F50, uses ExcelPv
            PlanRules.cs                        -- J4/K4/L4 + Feeplan Classic dynamic
            EopExtenderRules.cs                 -- K7/K8/K9/K10..K13
            LifeCoverRules.cs                   -- J17/J19
            TotalRules.cs                       -- F63/G63/H63/J5/K5

WillApp.Server.DataAccess.Entities/
    EstateCalculatorRuleset.cs                  -- ruleset row (immutable-after-use)
    EstateCalculatorRulesetTariff.cs            -- per-tariff decimal rows (Data!D16..D50 etc.)
    EstateCalculatorRulesetPlan.cs              -- per-plan MIB/EOP/GAP decimal rows
    EstateCalculatorRulesetConveyanceBand.cs    -- Data!F82:I86 rows
    EstateCalculatorRulesetTrustConfig.cs       -- Data!I50 + Data!D51 constants
    EstateCalculationSnapshot.cs                -- persisted per-user calculation
    EstateCalculationSnapshotInput.cs           -- normalized input JSON
    EstateCalculationSnapshotOutput.cs          -- normalized output JSON

WillApp.Server.DataAccess.Recovery/
    EstateCalculatorRulesetV1Seed.cs            -- seed the workbook-parity ruleset
    RecoveryDatabaseBootstrap.cs                -- add SeedEstateCalculatorRulesetV1Async(...)

WillApp.Server.DataAccess.Schema/
    Migration_Gate5B2C.sql                      -- new tables only (additive)

WillApp.Client/Pages/EstateCalculator/
    EstateCalculatorPage.razor
    EstateCalculatorPage.razor.cs
    EstateCalculatorSavedListPage.razor
    EstateCalculatorSavedListPage.razor.cs

WillApp.Client/Core/Models/
    EstateCalculatorModels.cs                   -- mirror the two DTOs
```

## Input DTO (mirrors `04_INPUT_OUTPUT_CONTRACT.md`)

```csharp
public sealed record EstateCalculatorInput(
    // Plan
    PlanCode Plan,                     // Calculator!C4

    // Adverts
    bool CreditorGazette,              // E6
    bool CreditorNewspaper,            // E7
    bool LdGazette,                    // E9
    bool LdNewspaper,                  // E10

    // Master fee
    bool MasterFeeMiddleBandR250to400, // E13
    decimal EstateValue,               // E14 (also drives F16 via E16 alias)

    // Vehicles
    int VehicleCount,                  // E18
    bool LicenceDiskRenewals,          // E19
    bool NatisDuplicate,               // E20
    bool VehicleValuations,            // E21

    // Firearms
    bool RunFirearmReport,             // E24
    int FirearmStorageMonths,          // E25

    // Property
    int PropertyCount,                 // E27
    decimal TotalPropertyValue,        // E28
    decimal TotalOutstandingBond,      // E29
    bool Conveyancing,                 // E30
    bool AttorneyDisbursements,        // E31
    bool RatesAndTaxClearances,        // E32
    bool LevyClearances,               // E33
    bool PropertyValuation,            // E34
    bool BondCancellationFees,         // E35

    // Businesses
    int BusinessCount,                 // E37
    bool BusinessValuation,            // E38

    // Provisions
    bool ProvisionalTaxPractitioner,   // E40
    bool CellphoneProvision,           // E41
    bool MultichoiceProvision,         // E42
    bool ProvisionalIncomeTax,         // E43
    bool MedicalAidProvision,          // E44
    bool BespokeExecutorServices,      // E45
    bool OtherProvisions,              // E46

    // Trust
    decimal TrustCapital,              // E48
    decimal TrustTermYears,            // E49
    bool TrustSelected,                // E50

    // Debts (E52 is computed as E29 — NOT accepted as input here)
    decimal HomeLoans,                 // E53
    decimal CarFinancing,              // E54
    decimal ShortTermLoans,            // E55
    decimal CreditCard,                // E56
    decimal ClothingAccounts,          // E57

    // Taxes (manual)
    decimal EstateDuty,                // E59
    decimal CapitalGainsTax,           // E60

    // EOP extenders
    bool EopLight,                     // J7
    bool EopClassic,                   // J8
    bool EopPremium,                   // J9

    // Life cover
    decimal ExistingLifeCover          // J18
);

public enum PlanCode {
    Coreplan = 0,
    FeeplanClassic = 1,
    Bronze = 2,
    Silver = 3,
    Gold = 4,
    Platinum = 5,
    Diamond = 6,
    Unlimited = 7
}
```

## Output DTO (mirrors § outputs of `04_INPUT_OUTPUT_CONTRACT.md`)

```csharp
public sealed record EstateCalculatorOutput(
    // Fees rows
    decimal ExecutorRemuneration_F16,
    decimal Conveyancing_F30,
    decimal TrustAdminFees_F50,
    decimal TotalFees_F63,

    // Disbursement rows
    decimal CreditorGazette_G6,
    decimal CreditorNewspaper_G7,
    decimal LdGazette_G9,
    decimal LdNewspaper_G10,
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

    // Cash liability rows
    decimal CellphoneProvision_H41,
    decimal MultichoiceProvision_H42,
    decimal ProvisionalIncomeTax_H43,
    decimal MedicalAidProvision_H44,          // <<< populated but NOT summed into H63/J17
    decimal OutstandingBond_H52,
    decimal HomeLoans_H53,
    decimal CarFinancing_H54,
    decimal ShortTermLoans_H55,
    decimal CreditCard_H56,
    decimal ClothingAccounts_H57,
    decimal EstateDuty_H59,
    decimal CapitalGainsTax_H60,
    decimal TotalCashLiability_H63,

    // Plan comparison
    decimal PlanMib_J4,                       // 9e21m possible for Unlimited
    decimal PlanEop_K4,
    decimal PlanGap_L4,
    decimal WhatINeedFees_J5,
    decimal WhatINeedDisbursements_K5,
    decimal MibDifference_J6,
    decimal EopDifference_K6,

    // EOP extenders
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

    // Metadata for audit
    string RulesetCode,                       // "ESTATE_FEE_V1"
    int RulesetVersion,                       // 1
    string WorkbookSha256                     // daf27c4b… (from ruleset row)
);
```

## Excel-compat function boundaries

### Decimal-safe (pure `decimal`)

- `IF(cond, a, b)` — `cond ? a : b`
- `AND(a, b)` — `a && b`
- `SUM(range)` — `range.Sum()`
- `MIN(a, b)` / `MAX(a, b)` — `Math.Min` / `Math.Max` on decimal
- Exact `VLOOKUP(key, table, colIndex, FALSE)` — dictionary lookup
- Approximate `VLOOKUP(key, table, colIndex, TRUE)` — largest-band-with-key-≥-band-base
- `ROUNDUP(value, digits)` — Excel away-from-zero rounding via `decimal.Round(value,
  digits, MidpointRounding.AwayFromZero)` **plus** ceiling behaviour for positive values
  (`Math.Ceiling(value * 10^digits) / 10^digits`)

### Double-only (the ONE boundary)

`ExcelPv.cs`:

```csharp
public static class ExcelPv
{
    /// <summary>
    /// Excel PV(rate, nper, pmt, fv, type). Uses double internally because Math.Pow with a
    /// negative rate on decimal is not supported. Convert inputs and result explicitly.
    /// Rounded to 2dp for currency parity with the workbook display format.
    /// </summary>
    public static decimal Pv(decimal rate, decimal nper, decimal pmt, decimal fv, int type)
    {
        double r = (double)rate;
        double n = (double)nper;
        double p = (double)pmt;
        double v = (double)fv;

        double pv;
        if (r == 0.0)
        {
            pv = -(p * n) - v;
        }
        else
        {
            double factor = Math.Pow(1 + r, -n);
            double annuity = (1 - factor) / r;
            if (type == 1) annuity *= (1 + r);
            pv = -p * annuity - v * factor;
        }

        return Math.Round((decimal)pv, 2, MidpointRounding.AwayFromZero);
    }
}
```

Every other calculation stays in `decimal`.

## Formula-to-method mapping (spot-check)

Every method must carry a comment naming the workbook cell and the manifest row from
`02_FORMULA_MANIFEST_134.md`:

```csharp
// Calculator!F30 (manifest #4 VISIBLE_OUTPUT)
// = IF(AND(E30="Yes", E28>0),
//      IF(E28 < Data!F83, Data!G82,
//         VLOOKUP(E28, Conveyance, 3, TRUE) *
//         ROUNDUP((E28 - VLOOKUP(E28, Conveyance, 1, TRUE)) /
//                 VLOOKUP(E28, Conveyance, 4, TRUE), 0) +
//         VLOOKUP(E28, Conveyance, 2, TRUE)),
//      0)
public static decimal Conveyancing(EstateCalculatorInput i, ConveyanceBand[] bands)
{
    if (!i.Conveyancing || i.TotalPropertyValue <= 0m) return 0m;

    // Bands are ordered ascending by lower bound (Data!F82:F86).
    if (i.TotalPropertyValue < bands[1].LowerBound) return bands[0].BaseFee;

    var band = bands.Last(b => b.LowerBound <= i.TotalPropertyValue);
    var increments = ExcelRoundUp.Ceiling(
        (i.TotalPropertyValue - band.LowerBound) / band.IncrementValue, 0);
    return band.IncrementFee * increments + band.BaseFee;
}
```

## Plan resolution (Q17 in `05_QUIRKS_AND_HAZARDS.md`)

```csharp
// Calculator!J4 = VLOOKUP($C$4, Data!$C$5:$G$12, 2, FALSE)   for MIB
public static decimal PlanMib(PlanCode plan, decimal totalFees_J5, PlanRuleset r)
{
    if (plan == PlanCode.FeeplanClassic)
    {
        // Data!D6 = Calculator!J5 * 90%
        return Math.Round(totalFees_J5 * 0.90m, 2, MidpointRounding.AwayFromZero);
    }
    return r[plan].Mib;  // Data!D7..D12 static values (including 9e21m for Unlimited)
}
```

## Ruleset persistence

Two ways to model plan-value + tariff data:

- **Structured** (recommended): `estate_calculator_ruleset` header row + `_tariff` +
  `_plan` + `_conveyance_band` child tables. Every constant traceable to a workbook cell in
  a `source_cell` text column.
- **JSON snapshot**: entire ruleset as one JSON blob in a `payload` column. Simpler to write,
  harder to query.

Prompt § Task 17 says "Use a structured normalized model where practical." Structured wins.

Schema outline:

```sql
CREATE TABLE estate_calculator_ruleset (
    id                   serial PRIMARY KEY,
    code                 text NOT NULL,             -- "ESTATE_FEE_V1"
    version              integer NOT NULL,
    title                text NOT NULL,
    workbook_filename    text NOT NULL,
    workbook_sha256      text NOT NULL,             -- daf27c4b...
    management_source    text NOT NULL,             -- "Estate Fees Calculator - Presenting Tool.xlsx"
    approval_status      integer NOT NULL,          -- ManagementWorkbookParity
    effective_from       timestamp NULL,            -- workbook is undated -> NULL
    created_at           timestamp NOT NULL,
    retired_at           timestamp NULL,
    disclaimer           text NOT NULL
);
CREATE UNIQUE INDEX ix_ecr_code_version ON estate_calculator_ruleset (code, version);

CREATE TABLE estate_calculator_ruleset_tariff (
    id            serial PRIMARY KEY,
    ruleset_id    integer NOT NULL REFERENCES estate_calculator_ruleset(id),
    code          text NOT NULL,       -- "GAZETTE_ADVERT", "MASTER_FEE_MIDDLE_BAND", etc.
    label         text NOT NULL,
    source_cell   text NOT NULL,       -- "Data!D16"
    amount        numeric NOT NULL     -- decimal — R40, R450, R7000, 0.04025, etc.
);

CREATE TABLE estate_calculator_ruleset_plan (
    id            serial PRIMARY KEY,
    ruleset_id    integer NOT NULL REFERENCES estate_calculator_ruleset(id),
    plan_code     integer NOT NULL,     -- PlanCode enum
    mib           numeric NULL,         -- NULL for Feeplan Classic (dynamic)
    eop           numeric NOT NULL,
    gap           numeric NOT NULL,
    source_row    text NOT NULL         -- "Data!D6:G6" etc.
);

CREATE TABLE estate_calculator_ruleset_conveyance_band (
    id            serial PRIMARY KEY,
    ruleset_id    integer NOT NULL REFERENCES estate_calculator_ruleset(id),
    band_index    integer NOT NULL,     -- 0..4
    lower_bound   numeric NOT NULL,
    base_fee      numeric NOT NULL,
    increment_fee numeric NOT NULL,
    increment_value numeric NOT NULL
);
CREATE UNIQUE INDEX ix_ecrcb_band ON estate_calculator_ruleset_conveyance_band (ruleset_id, band_index);

CREATE TABLE estate_calculation_snapshot (
    id                  bigserial PRIMARY KEY,
    ruleset_id          integer NOT NULL REFERENCES estate_calculator_ruleset(id),
    customer_id         integer NULL REFERENCES customer(id),
    estate_matter_id    integer NULL REFERENCES estate_matter(id),
    created_by          text NOT NULL REFERENCES account(id),
    created_at          timestamp NOT NULL,
    label               text NULL,
    input_payload_json  jsonb NOT NULL,             -- normalized EstateCalculatorInput
    output_payload_json jsonb NOT NULL,             -- normalized EstateCalculatorOutput
    workbook_sha256     text NOT NULL,              -- copied from ruleset for immutability
    row_version         integer NOT NULL DEFAULT 1
);
CREATE INDEX ix_ecs_customer ON estate_calculation_snapshot(customer_id);
CREATE INDEX ix_ecs_matter   ON estate_calculation_snapshot(estate_matter_id);
```

All money columns are `numeric` (PostgreSQL) mapped to `decimal` (C#). No floats stored.

## Authorization mirror

Follow the existing `RecordAuthorizationService` pattern. Add:

```csharp
Task<bool> CanAccessEstateCalculationSnapshotAsync(long snapshotId, CancellationToken ct);
```

which authorizes through the linked Customer or Estate Matter's existing authorization chain.
No new privileged role needed.

## Test surface (behavioural — matches gate prompt § Task 22)

Per formula group, unit tests in `Will-Server-master/WillApp.Server.RecoveryTests/`
`RecoveryGate5B2CTests.cs`:

- Master fee: 9 boundaries per prompt § B (zero, <R250k, =R250k, >R250k, <R400k, =R400k,
  >R400k, cap threshold, >cap).
- Conveyancing: 4 × 3 boundaries at R100k/R500k/R1m/R5m per prompt § F, plus zero and
  fractional cases.
- Trust: No / Yes+zero / representative / fractional / Yes with representative capital and
  multiple terms.
- Plan: every plan through `PlanMib` + `PlanEop` + `PlanGap` (7 plans × 3 values = 21 asserts),
  plus Feeplan Classic 90% dynamic.
- Medical Aid: three explicit tests — `H44` populated, `H63` excludes `H44`, `J17` excludes
  `H44`.

Excel-oracle scenarios (per prompt § Task 21): PowerShell drives Excel COM against a temp copy
of the workbook. Copy → open → inject inputs → `Application.Calculate()` → read outputs →
close → delete temp. Compare against engine result. Tolerance for the trust PV path only:
`|delta| ≤ R0.01`. All other rows: exact match.
