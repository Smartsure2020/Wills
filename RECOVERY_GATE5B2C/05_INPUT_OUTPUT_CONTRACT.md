# 05 — Input / Output Contract (as implemented)

Mirrors `RECOVERY_GATE5B2C_HANDOFF/04_INPUT_OUTPUT_CONTRACT.md` 1:1. The handoff bundle's contract
was implemented without deviation — every input cell and output cell listed there has an exact
namesake property in `EstateCalculatorInput`/`EstateCalculatorOutput`
(`Will-Server-master/WillApp.Server/Calculator/`).

## Inputs not accepted from the client

- `Calculator!E52` (outstanding bond mirror) — computed server-side from `TotalOutstandingBond` (`E29`). Accepting it separately would let a client desync the mirror from its source.
- `Calculator!E16` (estate value alias) — computed server-side from `EstateValue` (`E14`).

## Outputs never surfaced

- Any `Sheet1` value (hidden alternative trust table).
- `Data!D52`, `Data!I55` (hidden trust alternatives).
- ILB (plan column index 3) — `EstateCalculatorOutput` has no ILB property anywhere, and the
  Blazor UI never renders it (see `12_BLAZOR_UI.md`).

## Rounding

- Money outputs are `decimal`, computed at full precision through the engine, with
  `MidpointRounding.AwayFromZero` applied only where the workbook itself would apply a formatting
  round (the `ROUNDUP` inside conveyancing, and the final rounding inside `ExcelPv.Pv`).
- The API and UI display 2 decimal places (`"R"#,##0.00`-equivalent), matching the workbook's
  cell format, without truncating the underlying stored precision.
- See `13_ROUNDING_AND_DECIMAL_PRECISION.md` for the full policy, including why
  `estate_calculator_ruleset_tariff.amount` is stored at `numeric(28,8)` rather than the app's
  usual `numeric(18,2)` convention (percentage tariffs like `0.0038` would be destroyed by 2dp
  rounding).

## Request/response wrapper shapes (controller-level, not part of the workbook contract itself)

```
POST /api/EstateCalculator/Calculate
  Body: EstateCalculatorInput
  200: EstateCalculatorOutput

POST /api/EstateCalculator/Save
  Body: { Input: EstateCalculatorInput, CustomerId: int?, EstateMatterId: int?, Label: string? }
  200: EstateCalculatorSnapshotResponse { Id, RulesetId, RulesetCode, RulesetVersion, CustomerId, EstateMatterId, CreatedBy, DateCreated, Label, Input, Output }

GET /api/EstateCalculator/Get?snapshotId={long}
  200: EstateCalculatorSnapshotResponse

GET /api/EstateCalculator/List?customerId={int?}&estateMatterId={int?}
  200: EstateCalculatorSnapshotListItem[] { Id, CustomerId, EstateMatterId, CreatedBy, DateCreated, Label, TotalFees, TotalDisbursements, LifeCoverNeed }
```

See `11_API_ENDPOINTS.md` for authorization rules and `19_BROWSER_ACCEPTANCE.md` for real,
authenticated request/response evidence against a live database.
