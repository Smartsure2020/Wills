# Calculator Formula Traceability

Workbook: `Estate Fees Calculator - Presenting Tool.xlsx`.

Formula inventory: 56 formula cells on visible `Calculator`, 18 on hidden `Data`, and 60 on hidden `Sheet1`, for 134 formula records. The current application has no server-side formula engine. `Components/Calculator.razor.cs` contains six related client calculations: property total, estate total, executor value, conveyance value, trust fee value, and aggregate total. None provide full workbook parity.

Status interpretation:

- `Missing`: no equivalent current application function.
- `Partial`: a related client expression exists but inputs, formula, rounding, output or business meaning differs.
- `Ambiguous`: source workbook itself has competing or contradictory formulas and requires a decision before implementation.

## Visible Calculator formulas

| Cell | Exact workbook formula | Current equivalent | Inputs/output and precision | Parity |
|---|---|---|---|---|
| `J4` | `=VLOOKUP($C$4,Data!$C$5:$G$12,C6,FALSE)` | None | Plan type -> MIB | Missing |
| `K4` | `=VLOOKUP($C$4,Data!$C$5:$G$12,C7,FALSE)` | None | Plan type -> EOP | Missing |
| `L4` | `=VLOOKUP($C$4,Data!$C$5:$G$12,C8,FALSE)` | None | Plan type -> GAP | Missing |
| `J5` | `=F16+F30+F50` | None | Fee need total | Missing |
| `K5` | `=SUM(G6:G7)+SUM(G9:G10)+SUM(G13:G14)+SUM(G19:G21)+SUM(G24:G25)+SUM(G31:G35)+SUM(G40:G46)+G38` | None | Disbursement need total | Missing |
| `J6` | `=J4-J5` | None | MIB difference | Missing |
| `K6` | `=K4-K5` | None | EOP difference | Missing |
| `G6` | `=IF(E6= ChoiceName,Data!D16,0)` | None | Gazette choice -> disbursement | Missing |
| `G7` | `=IF(E7= ChoiceName,Data!D17,0)` | None | Newspaper choice -> disbursement | Missing |
| `G9` | `=IF(E9= ChoiceName,Data!D16,0)` | None | L&D Gazette -> disbursement | Missing |
| `G10` | `=IF(E10= ChoiceName,Data!D17,0)` | None | L&D newspaper -> disbursement | Missing |
| `K7` | `=IF(J7= ChoiceName,Data!D53,0)` | None | EOP Light extender | Missing |
| `K8` | `=IF(J8= ChoiceName,Data!D54,0)` | None | EOP Classic extender | Ambiguous |
| `K9` | `=IF(J9= ChoiceName,Data!D55,0)` | None | EOP Premium extender | Missing |
| `K10` | `=SUM(K7:K9)` | None | Extender total | Missing |
| `K11` | `=K5` | None | EOP need | Missing |
| `K12` | `=K10 + K4` | None | EOP total available | Missing |
| `K13` | `=K12-K11` | None | EOP difference | Missing |
| `G13` | `=IF(E13= ChoiceName,Data!D23,0)` | None | Master fee band | Missing |
| `G14` | `=MIN(MAX(((E14-400000)/100000)*200, 0), 7000)` | None | Master fee, capped | Missing |
| `E16` | `=E14` | None | Executable estate input alias | Missing |
| `F16` | `=E16*4.025%` | `_totalExecutorValue = 0.035m * 1.15m * _totalEstateValue` | Estate value -> fee; .NET decimal, no explicit rounding | Partial |
| `J17` | `=H41+H42+H43+E52+E53+E54+E55+E56+E57+E59+E60` | None | Other cash needs; omits `H44` | Ambiguous |
| `J19` | `=J18-J17` | None | Life-cover difference | Missing |
| `G19` | `=IF(E19= ChoiceName,Data!D28,0)*E18` | None | Vehicle licence | Missing |
| `G20` | `=IF(E20= ChoiceName,Data!D29,0)*E18` | None | NATIS duplicate | Missing |
| `G21` | `=IF(E21= ChoiceName,Data!D30,0)*E18` | None | Vehicle valuation | Missing |
| `G24` | `=IF(E24= ChoiceName,Data!D32,0)` | None | Firearm report | Missing |
| `G25` | `=E25*Data!D33` | None | Firearm storage | Missing |
| `F30` | `=IF(AND(E30 = "Yes", E28 >0), IF(E28< Data!F83, Data!G82, VLOOKUP(E28, Conveyance, 3, TRUE) * ROUNDUP((E28 - VLOOKUP(E28, Conveyance, 1, TRUE))/VLOOKUP(E28, Conveyance, 4, TRUE), 0) + VLOOKUP(E28, Conveyance, 2, TRUE)), 0)` | `_totalConveyanceValue = 0.025m * _totalPropertyValue * 1.15m` | Property value -> scale fee; workbook uses lookup/round-up, app uses percentage | Partial |
| `G31` | `=IF(E31= ChoiceName,Data!D36,0)*E27` | None | Attorney disbursement | Missing |
| `G32` | `=IF(E32= ChoiceName,Data!D37,0)` | None | Rates/tax clearance | Missing |
| `G33` | `=IF(E33= ChoiceName,Data!D38,0)` | None | Levy clearance | Missing |
| `G34` | `=IF(E34= ChoiceName,Data!D39,0)*E27` | None | Property valuation | Missing |
| `G35` | `=IF(E35= ChoiceName,Data!D40,0)` | None | Bond cancellation | Missing |
| `G38` | `=IF(E38= ChoiceName,Data!D42,0)*E37` | None | Business valuation | Missing |
| `G40` | `=IF(E40= ChoiceName,Data!D44,0)` | None | Tax practitioner | Missing |
| `H41` | `=IF(E41= ChoiceName,Data!D45,0)` | None | Cellphone cash liability | Missing |
| `H42` | `=IF(E42= ChoiceName,Data!D46,0)` | None | Multichoice cash liability | Missing |
| `H43` | `=IF(E43= ChoiceName,Data!D48,0)` | None | Provisional income tax | Missing |
| `H44` | `=IF(E44= ChoiceName,Data!D47,0)` | None | Medical aid cash liability | Ambiguous |
| `G45` | `=IF(E45= ChoiceName,Data!D49,0)` | None | Bespoke executor service | Missing |
| `G46` | `=IF(E46= ChoiceName,Data!D50,0)` | None | Other provision | Missing |
| `F50` | `=IF(E50= ChoiceName,Data!I53,0)` | `_totalFeesValue = (0.02m * estate) + 0.01m * term * estate` | Trust fee; workbook uses PV | Ambiguous |
| `E52` | `=E29` | None | Home loan alias | Missing |
| `H52` | `=E52` | None | Home loan cash liability | Missing |
| `H53` | `=E53` | None | Car financing cash liability | Missing |
| `H54` | `=E54` | None | Short-term loan cash liability | Missing |
| `H55` | `=E55` | None | Credit card cash liability | Missing |
| `H56` | `=E56` | None | Clothing account cash liability | Missing |
| `H57` | `=E57` | None | Other debt cash liability | Missing |
| `H59` | `=E59` | None | Estate duty manual input | Missing |
| `H60` | `=E60` | None | CGT manual input | Missing |
| `F63` | `=F16+F30+F50` | `_totalValue` includes related fee values but not the same output model | Fee total | Partial |
| `G63` | `=SUM(G6:G7)+SUM(G9:G10)+SUM(G13:G14)+SUM(G19:G21)+SUM(G24:G25)+SUM(G31:G35)+G38+G40+G45+G46` | None | Disbursement total | Missing |
| `H63` | `=SUM(H41:H43)+SUM(H52:H57)+SUM(H59:H60)` | None; current app has no cash-liability column | Omits `H44` | Ambiguous |

## Hidden Data formulas

| Cell | Exact workbook formula | Current equivalent | Parity |
|---|---|---|---|
| `D6` | `=Calculator!J5*90%` | None | Missing |
| `D37` | `=(Calculator!E28*0.38%)*4` | None | Missing |
| `D38` | `=(Calculator!E28*0.15%)*4` | None | Missing |
| `D40` | `=Calculator!E29*0.5%` | None | Missing |
| `E51` | `=Calculator!E48` | None | Missing |
| `F51` | `=Calculator!E49` | None | Missing |
| `I51` | `=E51*D51/100` | None | Missing |
| `D52` | `=((E51*0.82%)*F51)*2.1` | Current trust fee is different | Ambiguous |
| `I52` | `=F51` | None | Missing |
| `I53` | `=PV(I50, I52, -I51, 0, 0)` | Current trust fee has no PV | Ambiguous |
| `I55` | `=I53-I54` | None | Ambiguous |
| `F77` | `=E77 - VLOOKUP($E77, Conveyance, 1, TRUE)` | None | Missing |
| `G77` | `=VLOOKUP($E77, Conveyance, 2, TRUE)` | None | Missing |
| `H77` | `=VLOOKUP($E77, Conveyance, 3, TRUE)` | None | Missing |
| `I77` | `=VLOOKUP($E77, Conveyance, 4, TRUE)` | None | Missing |
| `J77` | `=ROUNDUP(F77/I77, 0)` | None | Missing; hidden test cell can divide by zero |
| `K77` | `=H77*J77 +G77` | None | Missing |
| `K78` | `=VLOOKUP($E77, Conveyance, 3, TRUE) * ROUNDUP((E77 - VLOOKUP($E77, Conveyance, 1, TRUE))/VLOOKUP($E77, Conveyance, 4, TRUE), 0) + VLOOKUP($E77, Conveyance, 2, TRUE)` | None | Missing; hidden test cell can divide by zero |

## Hidden Sheet1 trust formulas

The 60 formula records are a repeated 15-year projection. Each row `n` from 4 through 18 contains the following formulas, so the table below covers every formula cell in `Sheet1`:

| Cells | Exact formula pattern | Inputs/output | Current equivalent | Parity |
|---|---|---|---|---|
| `F1` | `=SUM(F4:F18)` | Sum of discounted payments | None | Missing |
| `D4` | `=C4*$D$2` | Year 1 payment | None | Missing |
| `E4` | `=C4-D4` | Year 1 remaining trust | None | Missing |
| `F4` | `=D4/(1+$F$2)^B4` | Year 1 present value | None | Missing |
| `C5:C18` | `=E[n-1]*(1+$C$2)` | Growth from previous remaining value | None | Ambiguous: conflicts with Data PV approach |
| `D5:D18` | `=C[n]*$D$2` | Annual payment | None | Ambiguous |
| `E5:E18` | `=C[n]-D[n]` | Remaining trust | None | Ambiguous |
| `F5:F18` | `=D[n]/(1+$F$2)^B[n]` | Discounted payment | None | Ambiguous |

For `n = 5..18`, the exact formulas are the same pattern with the row number substituted. The current application has no trust projection, PV, formula version, or output persistence. Workbook parity cannot be declared until the trust approach and discount-rate decision are made.

## Precision and storage

The EF model applies decimal precision `(18,2)` by convention to decimal properties. Calculation item values are persisted as decimal values, but the six current calculations are client-side only and their aggregate outputs are not saved as a calculation snapshot. The workbook does not specify a single rounding policy for all outputs; `ROUNDUP` is explicit in the conveyancing formulas. A server-side `decimal` rules engine and boundary tests are required after decisions.
