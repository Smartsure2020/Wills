# 03 — Visible Calculation Path

Dependency graph rooted at every `VISIBLE_OUTPUT`, then the seven critical parity decisions
the gate prompt asks explicitly.

## Dependency graph

Notation: `Calculator!X` → `Calculator!Y, Data!Z, …` means X depends directly on Y and Z. Leaf
`Calculator!Ex` cells are user inputs (no formula); leaf `Data!Dx` cells are constants (no
formula). Every non-leaf is itself in the manifest.

### Fees column (F)

```
Calculator!F16 (executor remuneration)
  = E16 * 4.025%
  Calculator!E16 = E14                          -- alias
    Calculator!E14                              -- INPUT: Estate value

Calculator!F30 (conveyancing)
  = IF(AND(E30="Yes", E28>0),
       IF(E28 < Data!F83, Data!G82,
          VLOOKUP(E28,Conveyance,3,TRUE)
            * ROUNDUP((E28 - VLOOKUP(E28,Conveyance,1,TRUE))
                      / VLOOKUP(E28,Conveyance,4,TRUE), 0)
            + VLOOKUP(E28,Conveyance,2,TRUE)),
       0)
  Calculator!E28                               -- INPUT: Total value of properties
  Calculator!E30                               -- INPUT: Yes/No conveyancing selected
  Data!F82:I86 (named "Conveyance")            -- CONSTANTS: 5-band conveyancing scale

Calculator!F50 (trust admin fees)
  = IF(E50=ChoiceName, Data!I53, 0)
  Calculator!E50                               -- INPUT: Yes/No trust selected
  Data!B1 (named "ChoiceName" = "Yes")
  Data!I53 = PV(Data!I50, Data!I52, -Data!I51, 0, 0)
    Data!I50 = -0.021143604168843876           -- CONSTANT: workbook's negative rate
    Data!I51 = Data!E51 * Data!D51 / 100
      Data!E51 = Calculator!E48                -- INPUT: Trust Capital
      Data!D51 = 0.82                          -- CONSTANT: trust admin fee %
    Data!I52 = Data!F51
      Data!F51 = Calculator!E49                -- INPUT: Trust Term (years)

Calculator!F63 (Total Fees)
  = F16 + F30 + F50
```

### Disbursements column (G)

Each disbursement row is a Yes/No gate against a tariff constant in Data column D, sometimes
multiplied by a count (`E18` vehicles, `E27` properties, `E37` businesses).

```
Calculator!G6  = IF(E6=ChoiceName,  Data!D16, 0)    -- Creditor Gazette advert    (R40)
Calculator!G7  = IF(E7=ChoiceName,  Data!D17, 0)    -- Creditor Newspaper advert (R450)
Calculator!G9  = IF(E9=ChoiceName,  Data!D16, 0)    -- L&D Gazette advert         (R40)
Calculator!G10 = IF(E10=ChoiceName, Data!D17, 0)    -- L&D Newspaper advert       (R450)
Calculator!G13 = IF(E13=ChoiceName, Data!D23, 0)    -- Master fee middle band     (R600)
Calculator!G14 = MIN(MAX(((E14-400000)/100000)*200, 0), 7000)
                                                    -- Master fee high band, capped R7,000
Calculator!G19 = IF(E19=ChoiceName, Data!D28, 0) * E18   -- Licence disk × vehicles  (R450)
Calculator!G20 = IF(E20=ChoiceName, Data!D29, 0) * E18   -- NATIS × vehicles         (R2,500)
Calculator!G21 = IF(E21=ChoiceName, Data!D30, 0) * E18   -- Vehicle valuation × vehicles (R1,350)
Calculator!G24 = IF(E24=ChoiceName, Data!D32, 0)         -- Firearm report           (R120)
Calculator!G25 = E25 * Data!D33                          -- Firearm storage months × R1,000
Calculator!G31 = IF(E31=ChoiceName, Data!D36, 0) * E27   -- Attorney × properties    (R15,000)
Calculator!G32 = IF(E32=ChoiceName, Data!D37, 0)         -- Rates & tax clearances = (E28*0.38%)*4
    Data!D37   = (Calculator!E28 * 0.38%) * 4
Calculator!G33 = IF(E33=ChoiceName, Data!D38, 0)         -- Levy clearances = (E28*0.15%)*4
    Data!D38   = (Calculator!E28 * 0.15%) * 4
Calculator!G34 = IF(E34=ChoiceName, Data!D39, 0) * E27   -- Property valuation × properties (R1,350)
Calculator!G35 = IF(E35=ChoiceName, Data!D40, 0)         -- Bond cancellation = E29*0.5%
    Data!D40   = Calculator!E29 * 0.5%
Calculator!G38 = IF(E38=ChoiceName, Data!D42, 0) * E37   -- Business valuation × businesses (R4,025)
Calculator!G40 = IF(E40=ChoiceName, Data!D44, 0)         -- Provisional tax practitioner (R2,500)
Calculator!G45 = IF(E45=ChoiceName, Data!D49, 0)         -- Bespoke executor services (R115)
Calculator!G46 = IF(E46=ChoiceName, Data!D50, 0)         -- Other provisions (R5,000)

Calculator!G63 (Total Disbursements)
  = SUM(G6:G7) + SUM(G9:G10) + SUM(G13:G14)
  + SUM(G19:G21) + SUM(G24:G25) + SUM(G31:G35)
  + G38 + G40 + G45 + G46
  -- G45 and G46 individually enumerated; G41..G44 do NOT feed disbursements.
```

### Cash Liability column (H)

```
Calculator!H41 = IF(E41=ChoiceName, Data!D45, 0)    -- Cellphone provision (R1,000)
Calculator!H42 = IF(E42=ChoiceName, Data!D46, 0)    -- Multichoice provision (R1,000)
Calculator!H43 = IF(E43=ChoiceName, Data!D48, 0)    -- Provisional income tax (R5,000)
Calculator!H44 = IF(E44=ChoiceName, Data!D47, 0)    -- Medical Aid provision (R8,000)  <<< CALCULATED BUT OMITTED FROM H63 AND J17
Calculator!H52 = E52                                -- Outstanding bond mirror (E52=E29)
Calculator!H53..H57 = E53..E57                      -- Home loans / car / short-term / credit card / clothing
Calculator!H59 = E59                                -- Estate Duty (manual input)
Calculator!H60 = E60                                -- Capital Gains Tax (manual input)

Calculator!H63 (Total Cash Liability)
  = SUM(H41:H43) + SUM(H52:H57) + SUM(H59:H60)
  -- H44 (medical aid) intentionally skipped; H58 is blank
```

### Plan/needs column (J, K, L)

```
Calculator!C6, C7, C8 = 2, 4, 5                     -- constants (integer column indexes)
                                                    -- INTO the plan VLOOKUP; note ILB column
                                                    -- (index 3) is deliberately skipped.

Calculator!J4 = VLOOKUP($C$4, Data!$C$5:$G$12, C6, FALSE)   -- MIB plan value
Calculator!K4 = VLOOKUP($C$4, Data!$C$5:$G$12, C7, FALSE)   -- EOP plan value
Calculator!L4 = VLOOKUP($C$4, Data!$C$5:$G$12, C8, FALSE)   -- GAP plan value

Calculator!J5 = F16 + F30 + F50                              -- "What I Need" (Fees)
Calculator!K5 = SUM(G6:G7)+SUM(G9:G10)+SUM(G13:G14)+SUM(G19:G21)
              +SUM(G24:G25)+SUM(G31:G35)+SUM(G40:G46)+G38
  -- Different shape from G63:
  -- * uses  SUM(G40:G46)  (7 cells)  instead of  G40+G45+G46 (3 cells)
  -- G41..G44 are formulas in H column (not G), so SUM(G40:G46) still
  --   only picks up G40, G45, G46 as non-blank sources.
  -- Net effect: mathematically K5 == G63. Preserved verbatim as workbook shape.

Calculator!J6 = J4 - J5     -- MIB plan surplus/shortfall
Calculator!K6 = K4 - K5     -- EOP plan surplus/shortfall

Calculator!K7 = IF(J7=ChoiceName, Data!D53, 0)      -- EOP Light extender  (R53,863)
Calculator!K8 = IF(J8=ChoiceName, Data!D54, 0)      -- EOP Classic extender <<< D54, NOT E54
Calculator!K9 = IF(J9=ChoiceName, Data!D55, 0)      -- EOP Premium extender (R215,452)
Calculator!K10 = SUM(K7:K9)                         -- Total extenders selected
Calculator!K11 = K5                                 -- "What I need EOP" mirror
Calculator!K12 = K10 + K4                           -- Total EOP capacity (plan + extenders)
Calculator!K13 = K12 - K11                          -- EOP surplus/shortfall

Calculator!J17 = H41 + H42 + H43
               + E52 + E53 + E54 + E55 + E56 + E57
               + E59 + E60
  -- Life-cover need. H44 medical aid deliberately excluded. E58 is a section header.

Calculator!J18 (input) = existing life cover on record
Calculator!J19 = J18 - J17                         -- Life-cover need vs available
```

### Hidden dependencies of visible outputs (must be reproduced)

| Cell | Formula | Consumed by | Notes |
| --- | --- | --- | --- |
| `Data!D6` | `=Calculator!J5*90%` | (nothing visible directly — the value is Feeplan Classic MIB) | Feeplan Classic MIB = 90% of current need. If the user selects Feeplan Classic in `C4`, the visible `J4` VLOOKUP returns this cell's live value. |
| `Data!D37` | `=(Calculator!E28*0.38%)*4` | `Calculator!G32` | Rates & tax clearances scale |
| `Data!D38` | `=(Calculator!E28*0.15%)*4` | `Calculator!G33` | Levy clearances scale |
| `Data!D40` | `=Calculator!E29*0.5%` | `Calculator!G35` | Bond cancellation scale |
| `Data!E51` | `=Calculator!E48` | `Data!I51 → Data!I53 → Calculator!F50` | Trust capital passthrough |
| `Data!F51` | `=Calculator!E49` | `Data!I52 → Data!I53 → Calculator!F50` | Trust term passthrough |
| `Data!I51` | `=E51*D51/100` | `Data!I53` | Annual trust payment (used with negative sign inside PV) |
| `Data!I52` | `=F51` | `Data!I53` | Trust nper |
| `Data!I53` | `=PV(I50, I52, -I51, 0, 0)` | `Calculator!F50` | **Authoritative trust result** — see § A below |

## The seven critical parity decisions

### A. Trust — `Calculator!F50` reads `Data!I53`, NOT `Data!D52` or `Sheet1!F1`

The visible path is unambiguous:

- `Calculator!F50 = IF(E50=ChoiceName, Data!I53, 0)`
- `Data!I53 = PV(I50, I52, -I51, 0, 0)`
- `I50 = -0.021143604168843876` (constant in workbook)
- `I51 = Data!E51 * Data!D51 / 100 = Calculator!E48 * 0.82 / 100`
- `I52 = Data!F51 = Calculator!E49`

Compact:

```
F50 = TrustSelected ? PV(rate = -0.021143604168843876,
                          nper = TrustTerm,
                          pmt  = -(TrustCapital * 0.0082),
                          fv   = 0,
                          type = 0)
                    : 0
```

**Not** used by any visible output:

- `Data!D52 = ((E51*0.82%)*F51)*2.1` — alternative closed-form trust admin fee. Cached to 0
  because E51/F51 are 0 while inputs are blank.
- `Sheet1!F1 = SUM(F4:F18)` — 15-year iterative present-value table using `+10%` rate
  (`Sheet1!F2 = 0.10`, cached 242 452.28). This is an entirely separate calculation on a
  hidden sheet, not reached from any visible output.

The engine must implement only the `Data!I53` PV path. Both alternatives are inventoried and
kept out of production code paths.

### B. Discount rate for trust PV = `-0.021143604168843876`

Yes, it is genuinely negative on the workbook. Do **not** substitute the positive `+10%` from
`Sheet1!F2`. This rate is a workbook constant, not a computed value. Preserve verbatim; do not
round or clean it.

Excel's `PV(rate, nper, pmt, fv, type)` with `type = 0` uses the formula
`PV = -pmt * ((1 - (1 + rate)^(-nper)) / rate) - fv * (1 + rate)^(-nper)`.

With a negative `rate`, `(1 + rate)` is `0.9789…` which is still positive; exponentiation is
well-defined. The engine must not guard against a negative rate.

### C. EOP Classic — `Calculator!K8` reads `Data!D54 = 107 724`, NOT the adjacent `Data!E54 = 107 726`

Visible dependency chain is explicit: `K8 → Data!D54`. The adjacent cell `Data!E54 = 107 726`
exists (informational alternative — probably the workbook author's cross-check) but is not
consumed anywhere. Ruleset seed must store `EOP_CLASSIC = 107724`.

### D. Medical Aid — calculated in `H44 = R8,000` but excluded from both totals that would use it

- `Calculator!H44 = IF(E44=ChoiceName, Data!D47, 0)` — Data!D47 = 8000. Row is visible.
- `Calculator!H63 = SUM(H41:H43) + SUM(H52:H57) + SUM(H59:H60)` — H44 skipped (the SUMs jump
  from H43 to H52).
- `Calculator!J17 = H41+H42+H43 + E52+E53+E54+E55+E56+E57 + E59+E60` — H44 skipped again.

The engine must display H44 as a row, exclude it from Total Cash Liability, and exclude it
from Life Cover Need. Document as intentional workbook parity, not a fix.

### E. Master fee — two-band structure, R7,000 cap only on the high band

The workbook models Master fee as two separate Yes/No visible rows plus one calculated:

- Row 13: `G13 = IF(E13=ChoiceName, Data!D23, 0)` — Yes/No for the "R250k–R400k → R600" band.
- Row 14: `G14 = MIN(MAX(((E14-400000)/100000)*200, 0), 7000)` — always calculates from the
  input estate value; capped at R7,000. No Yes/No gate.

So the total Master fee is `G13 + G14`. The gate prompt's expected formula for the high-band
is exactly what `G14` does. There is no ≤ R250,000 workbook row (it would be R0 in both bands).

The engine should model these as two separate line items to preserve visual parity, and let
the totals `K5`/`G63` do the addition.

### F. Feeplan Classic MIB = 90% of current need

`Data!D6 = Calculator!J5 * 90%`. When the user selects Feeplan Classic in `C4`, `J4`'s
VLOOKUP returns whatever `Data!D6` currently evaluates to — i.e. 90% of the total need. This
is a live formula in the plan table, not a static number.

Engine implication: the "MIB" cell needs to see the current calculated need, so the plan
VLOOKUP has to run after (or with knowledge of) the fees total. Cleaner in C# is to just
compute the MIB directly:

```csharp
decimal PlanMib(PlanCode plan, decimal totalFees) => plan switch {
    PlanCode.FeeplanClassic => Math.Round(totalFees * 0.90m, 2),
    _                       => PlanRuleset.Instance[plan].Mib
};
```

### G. Estate Duty and CGT — manual inputs, no calculation

`Calculator!E59` and `Calculator!E60` are user inputs. They appear in `H63` (via `H59`/`H60`
mirrors) and in `J17`. No formula computes or derives them. Do not add tax rules.

## Cells the engine does NOT need to implement

- All of `Sheet1` (60 formulas, hidden alternative trust table).
- `Data!D52` (alternative trust formula).
- `Data!I55` (`=I53-I54` — informational, not reached).
- `Data!F77:I77` and `Data!J77`, `K77`, `K78` (VLOOKUP demonstration; produces `#DIV/0!`).

These are documented in `05_QUIRKS_AND_HAZARDS.md` so they can be inventoried in the ruleset
manifest without being invoked at runtime.
