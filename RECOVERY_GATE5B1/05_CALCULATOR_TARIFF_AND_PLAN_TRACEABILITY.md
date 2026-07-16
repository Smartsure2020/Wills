# Calculator Tariff and Plan Traceability

## Visible sections and current coverage

| Management section | Workbook evidence | Current application | Status |
|---|---|---|---|
| Advertising for creditors and L&D account | `Calculator!D5:D10` | No section or choice input | Missing |
| Master fees / Letters of Executorship | `D11:D14` | No section; only generic total | Missing |
| Executor remuneration | `D15:D16` | Related client total using 3.5% plus VAT, not executable-estate input | Partial |
| Vehicles | `D17:D21` | Generic vehicle asset rows only | Partial |
| Firearms | `D22:D25` | None | Missing |
| Immovable property | `D26:D35` | Generic property rows, no property count/bond/scale | Partial |
| Businesses | `D36:D38` | None | Missing |
| Short-term settlements/provisions/cancellations | `D39:D46` | None | Missing |
| Trust administration | `D47:D50` | Related non-parity term calculation | Partial |
| Debt | `D51:D57` | Generic credit rows only | Partial |
| Taxes | `D58:D60` | None | Missing |
| Fees/disbursements/cash liability columns | `F4:H63` | No equivalent columns | Missing |
| MIB/EOP/GAP comparison | `J3:L19` | None | Missing |
| EOP extenders | `J7:K13` | None | Missing |
| Life-cover summary | `I14:J19` | None | Missing |
| Estimate disclaimer | `Calculator!D2` | None | Missing |

## Tariffs and plans requiring seed/configuration

| Workbook source | Requirement | Current source/seed | Status | Implementation note |
|---|---|---|---|---|
| `Data!C5:G12` | Coreplan, Feeplan Classic, Bronze, Silver, Gold, Platinum, Diamond, Unlimited and MIB/ILB/EOP/GAP values | No plan entity or seed | Missing | Create versioned plan/tariff set only after plan authority is confirmed. |
| `Data!D16:D17`, `D19:D20` | Gazette R40; newspaper R450 | No tariff seed | Missing | Confirm whether L&D values intentionally equal creditor values. |
| `Data!D23:D24` and `Calculator!G13:G14` | Master fee thresholds and R7,000 cap | No tariff seed | Missing | Confirm current authoritative amounts/effective date. |
| `Data!D28:D30` | Vehicle R450/R2,500/R1,350 | No tariff seed | Missing | Version and date. |
| `Data!D32:D33` | Firearm R120/R1,000 per month | No tariff seed | Missing | Version and date. |
| `Data!D36:D40` | Property disbursement/clearance/valuation/bond percentages | No tariff seed | Missing | Preserve exact formula decisions after approval. |
| `Data!D42` | Business valuation R4,025 | No tariff seed | Missing | Version and date. |
| `Data!D44:D50` | Provisions R2,500/R1,000/R1,000/R8,000/R5,000/R115/R5,000 | No tariff seed | Missing | Confirm use and category. |
| `Data!D53:D55`, `E54` | EOP Light R53,863; Classic R107,724/R107,726; Premium R215,452 | No plan seed | Ambiguous | Resolve Classic discrepancy before implementation. |
| `Data!F82:I86` | Conveyancing scale and increments | No table/seed | Missing | Treat as versioned scale, not UI magic numbers. |
| `Sheet1!C2:F2` | 12% growth, 0.83% payment, 10% discount, 15 years, R2m initial value | No trust config | Ambiguous | Conflicts with `Data!I50` negative discount and other trust formula. |

## Required versioning design

The implementation plan should use immutable version records for tariff sets, formula sets, plan values, conveyancing scales, and legal thresholds/waiting periods. A saved calculation must reference the tariff/formula/plan version used at creation and retain the effective date. A later tariff change must not change historical calculation output. Executor checklist instances must reference an immutable template version. Existing records must not be backfilled to a new version without explicit approval.
