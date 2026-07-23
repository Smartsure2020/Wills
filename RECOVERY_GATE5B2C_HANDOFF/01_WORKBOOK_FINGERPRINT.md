# 01 — Workbook Fingerprint

## Identity

| Field | Value |
| --- | --- |
| Filename | `Estate Fees Calculator - Presenting Tool.xlsx` |
| Authoritative location | `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\management-requirements\Estate Fees Calculator - Presenting Tool.xlsx` (outside the repo, per gate prompt) |
| Extraction source | Read-only sandbox copy at `/uploads/Estate Fees Calculator - Presenting Tool.xlsx` — byte-identical to the authoritative copy |
| Size | 30 498 bytes |
| SHA-256 | `daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df` |
| Modified in extraction? | **No** — Python opened a temp-directory copy only |
| Committed anywhere? | **No** — gitignored via prior gate's `.gitignore` patterns |

The PS session must recompute the SHA-256 against the authoritative external copy and confirm
it matches. If it differs, treat this handoff as stale and re-extract before implementing.

## Sheets

| Sheet | Visibility | Dimensions | Role |
| --- | --- | --- | --- |
| `Calculator` | visible | `B2:M111` | User-facing calculator; visible print area is `B2:M63` |
| `Data` | hidden | `B1:K165` | Lookup constants, plan values, tariff values, trust config |
| `Sheet1` | hidden | `B1:F18` | 15-row iterative trust table using `+10%` rate — **not** used by any visible output |

## Print area

The visible calculator is the range `B2:M63` on the `Calculator` sheet. Formulas outside this
range on `Calculator` are still on the visible sheet but are outside the print area — none of
them exist in this workbook (all 56 Calculator formulas fall within B2:M63).

## Named ranges

| Name | Refers to | Used by |
| --- | --- | --- |
| `ChoiceName` | `Data!$B$1` = `"Yes"` | All `IF(<cell>=ChoiceName, …, 0)` Yes/No gates on the Calculator sheet |
| `PlanType` | `Data!$C$5:$C$12` | Plan dropdown validation on `Calculator!C4` (Coreplan / Feeplan Classic / Bronze / Silver / Gold / Platinum / Diamond / Unlimited) |
| `Conveyance` | `Data!$F$82:$I$86` | `VLOOKUP(...)` inside the conveyancing formula `Calculator!F30` |

## Data validations

| Range | Type | Formula1 | Semantics |
| --- | --- | --- | --- |
| `C4` | list | `PlanType` | plan dropdown |
| `E6:E7` | list | `"Yes, No"` | creditor advert (Gazette / Newspaper) |
| `E9:E10` | list | `"Yes, No"` | L&D advert (Gazette / Newspaper) |
| `E13` | list | `"Yes, No"` | Master fee middle band (R250k–R400k → R600) |
| `E19:E21` | list | `"Yes, No"` | vehicle-specific selections |
| `E24` | list | `"Yes, No"` | firearm report |
| `E30:E35` | list | `"Yes, No"` | property-related selections (conveyancing, attorney, rates/tax, levy, valuation, bond) |
| `E38` | list | `"Yes, No"` | business valuation |
| `E40:E46` | list | `"Yes, No"` | provisions (provisional tax, cellphone, Multichoice, medical aid, provisional income tax, bespoke executor, other) |
| `E50` | list | `"Yes, No"` | trust administration on/off |
| `J7:J9` | list | `"Yes, No"` | EOP extender selection (Light / Classic / Premium) |

All validations captured by openpyxl. No other cell has a data-validation rule.

The gate prompt expected a Yes/No validation on `E50` — confirmed present. It also mentioned
that the Calculator print area is a defined name; openpyxl surfaces `Calculator`'s print area
via `Worksheet.print_area` (a page-setup attribute), not via `wb.defined_names`. That's an
openpyxl representation detail, not a workbook drift.

## Cached-value semantics

Every formula's `cached` value in `02_FORMULA_MANIFEST_134.md` is Excel's last-saved
recalculation result. Because the workbook was saved with all Yes/No inputs blank/No and all
numeric inputs blank, most cached values are 0 or `#DIV/0!`. The three `#DIV/0!` cells
(Data!J77/K77/K78) are helper/test scaffolding for a demo `Data!E77 = 99999` input; they are
not reachable from any visible output.

The PS session should treat cached values as **structural evidence** (this formula did execute
and produced this type of value), not as parity references. Parity references must come from
driving Excel COM against real synthetic scenarios.

## What the PS session must recheck

- SHA-256 against the external authoritative file — this bundle is only valid if they match.
- Number of formulas — must be 134. Any drift means the management workbook version has
  changed and this handoff is stale.
- Named ranges (`ChoiceName`, `PlanType`, `Conveyance`) — must all be present with the same
  refers-to.
- Data validations on the listed ranges.
