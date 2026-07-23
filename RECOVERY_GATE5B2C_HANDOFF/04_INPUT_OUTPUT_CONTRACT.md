# 04 — Input / Output Contract

Complete list of every visible input cell (drives the request DTO / client form) and every
visible output cell (drives the response DTO / result display).

## Inputs

Every input is either **Yes/No** (per the workbook's data validation) or a **number** (with
unit). All numeric inputs accept blank = zero (see `05_QUIRKS_AND_HAZARDS.md` § blank vs zero).

### Plan

| Cell | UI label | Type | Allowed values | Required | Downstream formulas |
| --- | --- | --- | --- | --- | --- |
| `C4` | Plan | dropdown (PlanType) | Coreplan, Feeplan Classic, Bronze, Silver, Gold, Platinum, Diamond, Unlimited | yes | `J4`, `K4`, `L4` VLOOKUPs |

### Creditor advert

| Cell | UI label | Type | Downstream |
| --- | --- | --- | --- |
| `E6` | Government Gazette | Yes/No | `G6` |
| `E7` | Other Newspaper (The Citizen) | Yes/No | `G7` |

### L&D advert

| Cell | UI label | Type | Downstream |
| --- | --- | --- | --- |
| `E9` | Government Gazette | Yes/No | `G9` |
| `E10` | Other Newspaper (The Citizen) | Yes/No | `G10` |

### Master fee + Estate value

| Cell | UI label | Type | Notes | Downstream |
| --- | --- | --- | --- | --- |
| `E13` | R250k–R400k band | Yes/No | Selects the R600 fixed fee | `G13` |
| `E14` | Estate value (R) | number, decimal | Also feeds executor remuneration via alias `E16=E14` | `G14`, `F16` (via `E16`) |

### Vehicles

| Cell | UI label | Type | Notes | Downstream |
| --- | --- | --- | --- | --- |
| `E18` | Number of vehicles | integer | Multiplier for G19, G20, G21 | `G19`, `G20`, `G21` |
| `E19` | Licence disk renewals | Yes/No | Per-vehicle when selected | `G19` |
| `E20` | NATIS duplicate | Yes/No | Per-vehicle when selected | `G20` |
| `E21` | Vehicle valuations | Yes/No | Per-vehicle when selected | `G21` |

### Firearms

| Cell | UI label | Type | Downstream |
| --- | --- | --- | --- |
| `E24` | Run firearm report | Yes/No | `G24` |
| `E25` | Firearm storage months | integer | `G25` (× R1,000) |

### Property

| Cell | UI label | Type | Notes | Downstream |
| --- | --- | --- | --- | --- |
| `E27` | Number of properties | integer | Multiplier for G31, G34 | `G31`, `G34` |
| `E28` | Total value of properties (R) | number, decimal | Feeds conveyancing + Data!D37/D38 | `F30`, `G32` (via `Data!D37`), `G33` (via `Data!D38`) |
| `E29` | Total outstanding bond (R) | number, decimal | Feeds `E52` and `Data!D40` | `H52` (via `E52=E29`), `G35` (via `Data!D40`) |
| `E30` | Conveyancing | Yes/No | Guards `F30` | `F30` |
| `E31` | Attorney disbursements | Yes/No | Per-property when selected | `G31` |
| `E32` | Rates & tax clearances | Yes/No | | `G32` |
| `E33` | Levy clearances | Yes/No | | `G33` |
| `E34` | Property valuation | Yes/No | Per-property when selected | `G34` |
| `E35` | Bond cancellation fees | Yes/No | | `G35` |

### Business

| Cell | UI label | Type | Notes | Downstream |
| --- | --- | --- | --- | --- |
| `E37` | Number of businesses | integer | Multiplier for G38 | `G38` |
| `E38` | Business valuation | Yes/No | Per-business when selected | `G38` |

### Provisions

| Cell | UI label | Type | Downstream |
| --- | --- | --- | --- |
| `E40` | Provisional tax practitioner fees | Yes/No | `G40` |
| `E41` | Cellphone provision | Yes/No | `H41` |
| `E42` | Multichoice (DSTV) provision | Yes/No | `H42` |
| `E43` | Provisional income tax | Yes/No | `H43` |
| `E44` | Medical Aid provision | Yes/No | `H44` (excluded from totals — see § D of `03`) |
| `E45` | Bespoke executor services | Yes/No | `G45` |
| `E46` | Other provisions | Yes/No | `G46` |

### Trust

| Cell | UI label | Type | Downstream |
| --- | --- | --- | --- |
| `E48` | Trust capital (R) | number, decimal | `Data!E51` → `I51` → `I53` |
| `E49` | Trust term (years) | number, decimal (workbook stores as generic number) | `Data!F51` → `I52` → `I53` |
| `E50` | Trust selected | Yes/No | Gates `F50` |

### Debt

| Cell | UI label | Type | Notes | Downstream |
| --- | --- | --- | --- | --- |
| `E52` | Outstanding bond mirror | (calculated) | `= E29` — do NOT accept as input; render as computed | `H52`, `J17` |
| `E53` | Home loans | number, decimal | | `H53`, `J17` |
| `E54` | Car financing | number, decimal | | `H54`, `J17` |
| `E55` | Short-term loans | number, decimal | | `H55`, `J17` |
| `E56` | Credit card | number, decimal | | `H56`, `J17` |
| `E57` | Clothing accounts | number, decimal | | `H57`, `J17` |

### Taxes (manual)

| Cell | UI label | Type | Notes | Downstream |
| --- | --- | --- | --- | --- |
| `E59` | Estate Duty | number, decimal | Manual estimate; **not** calculated | `H59`, `J17` |
| `E60` | Capital Gains Tax | number, decimal | Manual estimate; **not** calculated | `H60`, `J17` |

### EOP extenders

| Cell | UI label | Type | Downstream |
| --- | --- | --- | --- |
| `J7` | EOP Light | Yes/No | `K7` |
| `J8` | EOP Classic | Yes/No | `K8` |
| `J9` | EOP Premium | Yes/No | `K9` |

### Life cover (external input)

| Cell | UI label | Type | Notes | Downstream |
| --- | --- | --- | --- | --- |
| `J18` | Existing life cover on record | number, decimal | Not calculated by the workbook (no formula on `J18`) | `J19` |

## Outputs

Every output is decimal Rand, format `"R"#,##0.00`. Cached values in the workbook are all 0
because inputs are blank at save time.

### Fee rows

| Cell | Meaning | Formula |
| --- | --- | --- |
| `F16` | Executor remuneration | `= E16 * 4.025%` |
| `F30` | Conveyancing | see `03` § dependency graph |
| `F50` | Trust admin fees | `= IF(E50=Yes, Data!I53, 0)` — PV path |
| `F63` | **Total Fees** | `= F16 + F30 + F50` |

### Disbursement rows

| Cell | Meaning | Formula (short) |
| --- | --- | --- |
| `G6`  | Creditor Gazette advert | Yes/No × R40 |
| `G7`  | Creditor Newspaper advert | Yes/No × R450 |
| `G9`  | L&D Gazette advert | Yes/No × R40 |
| `G10` | L&D Newspaper advert | Yes/No × R450 |
| `G13` | Master fee middle band | Yes/No × R600 |
| `G14` | Master fee high band | `MIN(MAX(((E14-400000)/100000)*200, 0), 7000)` |
| `G19` | Licence disks | Yes/No × R450 × vehicles |
| `G20` | NATIS duplicates | Yes/No × R2,500 × vehicles |
| `G21` | Vehicle valuations | Yes/No × R1,350 × vehicles |
| `G24` | Firearm report | Yes/No × R120 |
| `G25` | Firearm storage | months × R1,000 |
| `G31` | Attorney disbursements | Yes/No × R15,000 × properties |
| `G32` | Rates & tax clearances | Yes/No × (E28 × 0.38% × 4) |
| `G33` | Levy clearances | Yes/No × (E28 × 0.15% × 4) |
| `G34` | Property valuation | Yes/No × R1,350 × properties |
| `G35` | Bond cancellation | Yes/No × (E29 × 0.5%) |
| `G38` | Business valuation | Yes/No × R4,025 × businesses |
| `G40` | Provisional tax practitioner | Yes/No × R2,500 |
| `G45` | Bespoke executor services | Yes/No × R115 |
| `G46` | Other provisions | Yes/No × R5,000 |
| `G63` | **Total Disbursements** | `SUM(G6:G7)+SUM(G9:G10)+SUM(G13:G14)+SUM(G19:G21)+SUM(G24:G25)+SUM(G31:G35)+G38+G40+G45+G46` |

### Cash Liability rows

| Cell | Meaning | Formula |
| --- | --- | --- |
| `H41` | Cellphone provision | Yes/No × R1,000 |
| `H42` | Multichoice provision | Yes/No × R1,000 |
| `H43` | Provisional income tax | Yes/No × R5,000 |
| `H44` | Medical Aid provision | Yes/No × R8,000  ← calculated, **excluded from H63 and J17** |
| `H52`–`H57` | Debt items | mirror of `E52`–`E57` |
| `H59` | Estate Duty | mirror of `E59` |
| `H60` | Capital Gains Tax | mirror of `E60` |
| `H63` | **Total Cash Liability** | `SUM(H41:H43) + SUM(H52:H57) + SUM(H59:H60)` |

### Plan / EOP comparison rows

| Cell | Meaning | Formula |
| --- | --- | --- |
| `J4` | Plan MIB | `VLOOKUP(C4, plan-table, 2, FALSE)` |
| `K4` | Plan EOP | `VLOOKUP(C4, plan-table, 4, FALSE)` |
| `L4` | Plan GAP | `VLOOKUP(C4, plan-table, 5, FALSE)` |
| `J5` | What I Need (Fees) | `F16 + F30 + F50` (== `F63`) |
| `K5` | What I Need (Disbursements) | mathematically identical to `G63` |
| `J6` | MIB difference | `J4 - J5` |
| `K6` | EOP difference | `K4 - K5` |
| `K7` | EOP Light extender value | Yes/No × R53,863 |
| `K8` | EOP Classic extender value | Yes/No × R107,724 (from Data!D54, NOT E54) |
| `K9` | EOP Premium extender value | Yes/No × R215,452 |
| `K10` | Total extenders | `SUM(K7:K9)` |
| `K11` | What I need EOP | `= K5` |
| `K12` | Total EOP capacity | `K10 + K4` |
| `K13` | EOP surplus/shortfall | `K12 - K11` |

### Life cover rows

| Cell | Meaning | Formula |
| --- | --- | --- |
| `J17` | Life-cover need | `H41+H42+H43 + E52+E53+E54+E55+E56+E57 + E59+E60` (H44 excluded) |
| `J19` | Life-cover difference | `J18 - J17` |

## What the response DTO must NOT include

- Any Sheet1 output (all hidden alternative).
- `Data!D52`, `Data!I55` (hidden alternatives / informational).
- ILB values from the plan VLOOKUP (Data column 3). The visible workbook does not read
  index 3 — `C6=2, C7=4, C8=5`. Do not display ILB.

## Rounding

Workbook uses `"R"#,##0.00` format for all money cells (2 decimal places). Excel `ROUNDUP` is
used inside the conveyancing formula for band-position calculation (integer count of increments
above the band base). Otherwise, no explicit rounding is applied by any visible formula —
Excel just displays 2 dp of the raw double result. The engine should compute in `decimal` and
display with `.ToString("N2")` / `"R#,##0.00"` culture-formatting.
