# 05 — Workbook Quirks and Implementation Hazards

Every quirk observed during extraction, why the engine must preserve or work around it, and
what would break if a naïve "fix" was applied.

## Q1 — Medical Aid is calculated but omitted from every consuming total

Symptom in workbook:
- `Calculator!H44 = IF(E44=ChoiceName, Data!D47, 0)` — Medical Aid provision, R8,000, shown
  in its own visible row.
- `Calculator!H63 = SUM(H41:H43) + SUM(H52:H57) + SUM(H59:H60)` — H44 skipped.
- `Calculator!J17 = H41+H42+H43 + E52+E53+E54+E55+E56+E57 + E59+E60` — H44 skipped again.

Rationale (per gate prompt): management-supplied workbook parity. Do **not** silently include
H44 in either total.

Engine implication: the response DTO must return `MedicalAidCashLiability` as its own field,
and neither `TotalCashLiability` nor `LifeCoverNeed` may sum it in.

Naïve fix that would break parity: adding `H44` to `SUM(H41:H44)` in the total to "fix the
gap". Do not do this.

## Q2 — Trust has three formulas, two are decoy

- `Data!I53 = PV(I50, I52, -I51, 0, 0)` — reached by `Calculator!F50`. **Authoritative.**
- `Data!D52 = ((E51*0.82%)*F51)*2.1` — closed-form alternative, not reached by any visible cell.
- `Sheet1!F1 = SUM(F4:F18)` (60 formulas across 15 iterative rows using `+10%` rate) —
  entirely separate calculation, not reached.

The three approaches produce different numbers for the same inputs. Only I53 matters for
parity. The other two must be inventoried in the ruleset manifest but not called at runtime.

Do not use `Sheet1!F2 = 0.10` as the discount rate; the visible path uses `Data!I50 =
-0.021143604168843876`. See Q3.

## Q3 — Trust discount rate is negative

`Data!I50 = -0.021143604168843876`. Do not "correct" the sign, do not truncate the precision.

`PV(rate, nper, pmt, fv, type)` with `rate = -0.0211436…`:

- `(1 + rate) = 0.9788564…` (positive, so `(1+rate)^nper` is well defined for any real nper).
- Excel's PV formula for `type = 0` collapses to `-pmt * ((1 - (1+rate)^(-nper)) / rate)` when
  `fv = 0`.
- `-pmt` when `pmt` is stored as `-I51` inside the formula becomes `+I51` — i.e. `Calculator!
  E48 * 0.82 / 100`.

The engine's PV compatibility function must handle negative rates without special-casing.

## Q4 — Unlimited plan MIB is `9e+21` (Excel scientific notation)

`Data!C12` label is "Unlimited"; `Data!D12` is `9e+21`. In Excel this is a `double`. The plan
VLOOKUP `Calculator!J4` returns this value directly when `C4 = "Unlimited"`.

`decimal` in C# supports values up to approximately `7.9228 × 10^28`, so `9e21` **is
representable**, but multiplying it or dividing it may overflow.

Engine implication:

- Store `PlanRuleset.Unlimited.Mib` as `decimal` — 9e21m is fine.
- Format for display: "R9 000 000 000 000 000 000 000.00" is technically correct but useless;
  render Unlimited as literal "Unlimited" in the client MIB field and only substitute the
  numeric value when doing plan-need arithmetic (J6 = J4 - J5).
- `J6 = J4 - J5` when `J4 = 9e21m` and `J5` is any realistic fee still fits in `decimal`.
- If a future plan value pushes past `decimal.MaxValue`, the engine should throw a checked
  exception before hitting silent overflow.

Do not "reduce Unlimited to an arbitrary smaller amount" (gate prompt § 12 rule 4).

## Q5 — Estate value is duplicated across `E14` and `E16`

`Calculator!E16 = E14` (alias). `E14` is the user input; `E16` is the visible cell in the
executor-remuneration row.

Preserve the alias in the render (row 16 shows the value the user typed on row 14) but treat
`E14` as the canonical input. Don't accept both as separate inputs.

## Q6 — Two mathematically identical Total Disbursements formulas

`Calculator!G63` and `Calculator!K5` compute the same number but through different SUM shapes:

- `G63 = SUM(G6:G7)+SUM(G9:G10)+SUM(G13:G14)+SUM(G19:G21)+SUM(G24:G25)+SUM(G31:G35)+G38+G40+G45+G46`
- `K5  = SUM(G6:G7)+SUM(G9:G10)+SUM(G13:G14)+SUM(G19:G21)+SUM(G24:G25)+SUM(G31:G35)+SUM(G40:G46)+G38`

`SUM(G40:G46)` picks up 7 cells but only `G40`, `G45`, `G46` have formulas — the rest (G41–G44)
have formulas in the H column instead, so the G-column cells there are blank. Mathematically
`K5 == G63`. Preserve the two separate visible cells; do not "unify" them into one.

## Q7 — `E52` and `H52` both mirror `E29` (outstanding bond)

- `Calculator!E52 = E29` — visible row 52 in the debt section shows the bond figure.
- `Calculator!H52 = E52` — cash liability row mirrors it.

So the outstanding bond appears three times (as the input on E29, as the debt line E52/H52,
and as a bond-cancellation-fee driver via Data!D40 → G35). Preserve; do not deduplicate.

## Q8 — E58 is a blank section header row inside J17's addition

`Calculator!J17 = H41+H42+H43+E52+E53+E54+E55+E56+E57+E59+E60` — note the jump from `E57` to
`E59`. `E58` is `TAXES:` label (blank value cell). Excel treats blank as 0 in `+`, so
`+E58+E59+…` would be identical to `+E59+…`; the workbook author simply omitted `E58` from the
formula for clarity.

Engine implication: preserve the exact set summed (the E52..E57 range + E59+E60). Adding
E58 would break parity only if E58 stopped being blank, which it never is on the visible sheet.

## Q9 — `Data!F77:K78` block produces `#DIV/0!` in the saved workbook

- `Data!E77 = 99999` (constant hardcoded demo value).
- `Data!F77` through `Data!I77` — VLOOKUP demonstration returning conveyancing table columns.
- `Data!J77 = ROUNDUP(F77/I77, 0)` — divides by `Data!I77` which is 0 in the demo, hence
  `#DIV/0!`.
- `Data!K77 = H77*J77 + G77` — inherits the DIV/0.
- `Data!K78` — same VLOOKUP expression as the main conveyancing formula.

None of these cells is reached by any visible output. The `#DIV/0!` values persist in the
saved file but are invisible.

Engine implication: do not implement any of these cells. Do not raise an error at runtime for
the "existence" of #DIV/0! in Data — it is scaffolding, not a live production value.

## Q10 — Conveyancing formula's `IF(E28 < Data!F83, Data!G82, …)` clamps low-value estates

`Data!F82:F86` = `[0, 100000, 500000, 1000000, 5000000]` (band lower bounds).
`Data!G82:G86` = `[5710, 5710, 12990, 21790, 56990]` (band base fees).

The guard `IF(E28 < Data!F83, Data!G82, …)` says: "if estate value < 100,000, return the flat
R5,710 base." Above that threshold, the VLOOKUP + ROUNDUP scale calculation runs.

Preserve exactly. Do not derive a different low-band handling.

## Q11 — Blank vs zero in inputs

Excel treats a blank cell as 0 in arithmetic (`E14 + 100` = 100 if E14 is blank), but the
`IF(cell="Yes", …, 0)` gates evaluate blank as **not-equal-to** "Yes", so they resolve to 0.

Engine implication:

- Numeric inputs default to 0 when omitted/blank. Reject explicit non-numeric strings with a
  400.
- Yes/No inputs must be canonicalized. Accept `null`, blank string, and `"No"` all as **not
  selected**; accept `"Yes"` only for selected.
- Do **not** treat missing = "No" as invalid input; the workbook doesn't.

## Q12 — `Calculator!E14 = 0` alone still triggers `G14 = 0`

`G14 = MIN(MAX(((E14-400000)/100000)*200, 0), 7000)`. When `E14 = 0`:

- `(0 - 400000)/100000 * 200 = -800`
- `MAX(-800, 0) = 0`
- `MIN(0, 7000) = 0`

So `G14` is always ≥ 0. The `MAX(…, 0)` guard is doing real work. Preserve.

## Q13 — Plan VLOOKUP indexes skip ILB (column 3)

- `Calculator!C6 = 2` → MIB
- `Calculator!C7 = 4` → EOP
- `Calculator!C8 = 5` → GAP

Column 3 (`Data!D5:D12` minus one because VLOOKUP is 1-based inside the range starting at C5)
would be ILB. The workbook has ILB values (Bronze R17,954, Silver R39,559, etc.) but the
visible calculator does not read them. Do not surface ILB in the response.

If the client wants to hint at ILB for future use, include the value in the ruleset seed but
mark it non-visible. Do not expose in the response DTO.

## Q14 — Cached values were saved with all inputs blank/zero

Every `cached` field in `02_FORMULA_MANIFEST_134.md` is Excel's last-saved recalculation. Since
inputs are blank, most cached values are `0`. Cached values in `Sheet1` and the plan-value
constants (Data!D6:G12) are not zero because those rows don't depend on Calculator inputs.

Cached values are structural evidence (this formula did evaluate) but not parity references.

## Q15 — Do not "correct" workbook whitespace in formula text

Formulas contain literal double-spaces, spaces around operators, and inconsistent spacing:

- `=IF(E13= ChoiceName,Data!D23,0)`
- `=MIN(MAX(((E14-400000)/100000)*200, 0),   7000)`
- `=IF(E30 = "Yes", E28 >0)` inside the conveyancing formula

Excel is whitespace-insensitive here so the values are identical to normalized versions. The
engine C# code doesn't need to mirror the whitespace; comment references to workbook cells
should quote the raw formula for traceability.

## Q16 — Conveyancing formula uses literal `"Yes"`, not `ChoiceName`

The other 20+ Yes/No gates use `IF(E<n>=ChoiceName, ...)`. `F30` alone uses `IF(AND(E30="Yes",
E28>0), ...)`. Behaviour is identical since `ChoiceName = "Yes"`, but the pattern is
inconsistent. Preserve; note in code comment on the conveyancing method.

## Q17 — Feeplan Classic MIB is a live formula, not a static number

`Data!D6 = Calculator!J5 * 90%`. If you seed the ruleset with a static "Feeplan Classic MIB
= R0" value, plan-differencing (`J6 = J4 - J5`) will give the wrong answer for that plan.

Simplest engine solution: compute Feeplan Classic MIB inline from the total fees (see
`06_SUGGESTED_IMPLEMENTATION_MAP.md` § plan resolution). Ruleset seed for Feeplan Classic
should record `MIB = null` (or a marker like `MIB_FORMULA = 'FEES * 0.90'`) not a raw number.
