# 13 — Rounding and Decimal Precision Policy

## `decimal` everywhere except one boundary

Every input, intermediate value, and output in `WillApp.Server/Calculator/` is `decimal`. The
sole exception is `ExcelPv.Pv` (`Calculator/Excel/ExcelPv.cs`), which converts to `double` at
entry, does the PV math, and converts back to `decimal` (rounded to 2dp, `AwayFromZero`) at exit —
because `Math.Pow` has no `decimal` overload and the workbook's trust discount rate is genuinely
negative. This is the gate's non-negotiable boundary #5, honoured with an explicit, commented,
single-purpose function — not a general-purpose "use double when convenient" pattern.

## Where rounding actually happens

- `ExcelPv.Pv` — `Math.Round(pv, 2, MidpointRounding.AwayFromZero)`, matching the workbook's
  `"R"#,##0.00` display format for the one cell where a real double-to-decimal boundary exists.
- `ExcelMath.RoundUp` — reproduces Excel's `ROUNDUP(value, digits)` (away-from-zero ceiling), used
  only inside the conveyancing formula's increment-count calculation.
- `PlanRules.PlanMib` (Feeplan Classic) — `Math.Round(totalFees * 0.90m, 2, AwayFromZero)`, matching
  the workbook's display rounding since `Data!D6`'s formula result is itself a formatted currency
  cell.

Everywhere else, the engine does **not** round intermediate values — it carries full `decimal`
precision through every addition, exactly like Excel carries full double precision through every
cell reference before the *display* format rounds to 2dp. This matches the handoff bundle's
explicit guidance: "Otherwise, no explicit rounding is applied by any visible formula — Excel just
displays 2dp of the raw double result."

## Database storage precision

The app-wide EF convention (`ConfigureConventions` → `numeric(18,2)`) is correct for money, but
three ruleset columns needed explicit overrides because they hold non-money constants at
different scales — see `08_MIGRATION_AND_SCHEMA.md` § Precision overrides for the exact columns
and reasoning (`estate_calculator_ruleset_tariff.amount numeric(28,8)`,
`estate_calculator_ruleset_plan.mib numeric(29,2)`,
`estate_calculator_ruleset.trust_discount_rate numeric(19,18)`).

## Display formatting

The client formats every money value with 2 decimal places (Rand currency style), consistent with
the workbook's own cell format — see `12_BLAZOR_UI.md`.
