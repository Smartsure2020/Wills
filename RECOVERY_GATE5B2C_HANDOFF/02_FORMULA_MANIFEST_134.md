# 02 — Complete 134-Formula Manifest

Every formula in `Estate Fees Calculator - Presenting Tool.xlsx`, classified.

## Class definitions

- **VISIBLE_OUTPUT** — cell is inside the visible print area `Calculator!B2:M63`. Must be
  reproduced by the calculator engine and parity-tested against Excel.
- **HIDDEN_DEP_OF_VISIBLE** — cell is not directly visible but is required by the transitive
  dependency graph of at least one `VISIBLE_OUTPUT`. Must be reproduced (as an internal
  helper), parity-tested indirectly through the visible output that consumes it.
- **HIDDEN_ALTERNATIVE** — cell is on a hidden sheet, evaluates fine, but is not reached by any
  visible output. Inventoried here; **not** implemented by the engine. Includes Data!D52
  (alternative trust formula) and everything on Sheet1 (alternative iterative trust table using
  `+10%` rate).
- **HELPER_TEST_ORPHAN** — cell exists as a manual demo/scaffolding row (Data!F77:I77 for the
  conveyancing VLOOKUP demonstration against `Data!E77`). No visible output depends on it.
  Not implemented.
- **HELPER_ERROR_TEST** — same demo block, produces `#DIV/0!` because the demo input value in
  `Data!E77` causes a division-by-zero in `Data!J77` (`ROUNDUP(F77/I77, 0)`). Errors persist in
  the saved workbook but do not surface anywhere the user can see. Not implemented.

## Class totals

| Class | Count |
| --- | --- |
| `VISIBLE_OUTPUT` | 56 |
| `HIDDEN_DEP_OF_VISIBLE` | 9 |
| `HIDDEN_ALTERNATIVE` | 62 |
| `HELPER_TEST_ORPHAN` | 4 |
| `HELPER_ERROR_TEST` | 3 |
| **Total** | **134** |

## Full table

Rows sorted by sheet, then column, then row. `Cached` = Excel's last-saved result. Long
formulas are shown verbatim (line-wrapping is a rendering artefact).

| # | Sheet | Cell | Class | Cached | Formula | Direct dependencies |
|---|-------|------|-------|--------|---------|---------------------|
| 1 | Calculator | E16 | VISIBLE_OUTPUT | 0 | `=E14` | Calculator!E14 |
| 2 | Calculator | E52 | VISIBLE_OUTPUT | 0 | `=E29` | Calculator!E29 |
| 3 | Calculator | F16 | VISIBLE_OUTPUT | 0 | `=E16*4.025%` | Calculator!E16 |
| 4 | Calculator | F30 | VISIBLE_OUTPUT | 0 | `=IF(AND(E30 = "Yes", E28 >0),  IF(E28< Data!F83,  Data!G82, VLOOKUP(E28, Conveyance, 3, TRUE)  *  ROUNDUP((E28 - VLOOKUP(E28, Conveyance, 1, TRUE))/VLOOKUP(E28, Conveyance, 4, TRUE),  0)   + VLOOKUP(E28, Conveyance, 2, TRUE)), 0)` | Calculator!E28, Calculator!E30, Data!F82, Data!F83, Data!F84, Data!F85 (+16 more) |
| 5 | Calculator | F50 | VISIBLE_OUTPUT | 0 | `=IF(E50= ChoiceName,Data!I53,0)` | Calculator!E50, Data!B1, Data!I53 |
| 6 | Calculator | F63 | VISIBLE_OUTPUT | 0 | `=F16+F30+F50` | Calculator!F16, Calculator!F30, Calculator!F50 |
| 7 | Calculator | G6 | VISIBLE_OUTPUT | 0 | `=IF(E6= ChoiceName,Data!D16,0)` | Calculator!E6, Data!B1, Data!D16 |
| 8 | Calculator | G7 | VISIBLE_OUTPUT | 0 | `=IF(E7= ChoiceName,Data!D17,0)` | Calculator!E7, Data!B1, Data!D17 |
| 9 | Calculator | G9 | VISIBLE_OUTPUT | 0 | `=IF(E9= ChoiceName,Data!D16,0)` | Calculator!E9, Data!B1, Data!D16 |
| 10 | Calculator | G10 | VISIBLE_OUTPUT | 0 | `=IF(E10= ChoiceName,Data!D17,0)` | Calculator!E10, Data!B1, Data!D17 |
| 11 | Calculator | G13 | VISIBLE_OUTPUT | 0 | `=IF(E13= ChoiceName,Data!D23,0)` | Calculator!E13, Data!B1, Data!D23 |
| 12 | Calculator | G14 | VISIBLE_OUTPUT | 0 | `=MIN(MAX(((E14-400000)/100000)*200, 0),   7000)` | Calculator!E14 |
| 13 | Calculator | G19 | VISIBLE_OUTPUT | 0 | `=IF(E19= ChoiceName,Data!D28,0)*E18` | Calculator!E18, Calculator!E19, Data!B1, Data!D28 |
| 14 | Calculator | G20 | VISIBLE_OUTPUT | 0 | `=IF(E20= ChoiceName,Data!D29,0)*E18` | Calculator!E18, Calculator!E20, Data!B1, Data!D29 |
| 15 | Calculator | G21 | VISIBLE_OUTPUT | 0 | `=IF(E21= ChoiceName,Data!D30,0)*E18` | Calculator!E18, Calculator!E21, Data!B1, Data!D30 |
| 16 | Calculator | G24 | VISIBLE_OUTPUT | 0 | `=IF(E24= ChoiceName,Data!D32,0)` | Calculator!E24, Data!B1, Data!D32 |
| 17 | Calculator | G25 | VISIBLE_OUTPUT | 0 | `=E25*Data!D33` | Calculator!E25, Data!D33 |
| 18 | Calculator | G31 | VISIBLE_OUTPUT | 0 | `=IF(E31= ChoiceName,Data!D36,0)*E27` | Calculator!E27, Calculator!E31, Data!B1, Data!D36 |
| 19 | Calculator | G32 | VISIBLE_OUTPUT | 0 | `=IF(E32= ChoiceName,Data!D37,0)` | Calculator!E32, Data!B1, Data!D37 |
| 20 | Calculator | G33 | VISIBLE_OUTPUT | 0 | `=IF(E33= ChoiceName,Data!D38,0)` | Calculator!E33, Data!B1, Data!D38 |
| 21 | Calculator | G34 | VISIBLE_OUTPUT | 0 | `=IF(E34= ChoiceName,Data!D39,0)*E27` | Calculator!E27, Calculator!E34, Data!B1, Data!D39 |
| 22 | Calculator | G35 | VISIBLE_OUTPUT | 0 | `=IF(E35= ChoiceName,Data!D40,0)` | Calculator!E35, Data!B1, Data!D40 |
| 23 | Calculator | G38 | VISIBLE_OUTPUT | 0 | `=IF(E38= ChoiceName,Data!D42,0)*E37` | Calculator!E37, Calculator!E38, Data!B1, Data!D42 |
| 24 | Calculator | G40 | VISIBLE_OUTPUT | 0 | `=IF(E40= ChoiceName,Data!D44,0)` | Calculator!E40, Data!B1, Data!D44 |
| 25 | Calculator | G45 | VISIBLE_OUTPUT | 0 | `=IF(E45= ChoiceName,Data!D49,0)` | Calculator!E45, Data!B1, Data!D49 |
| 26 | Calculator | G46 | VISIBLE_OUTPUT | 0 | `=IF(E46= ChoiceName,Data!D50,0)` | Calculator!E46, Data!B1, Data!D50 |
| 27 | Calculator | G63 | VISIBLE_OUTPUT | 0 | `=SUM(G6:G7)+SUM(G9:G10)+SUM(G13:G14)+SUM(G19:G21)+SUM(G24:G25)+SUM(G31:G35)+G38+G40+G45+G46` | Calculator!G10, Calculator!G13, Calculator!G14, Calculator!G19, Calculator!G20, Calculator!G21 (+14 more) |
| 28 | Calculator | H41 | VISIBLE_OUTPUT | 0 | `=IF(E41= ChoiceName,Data!D45,0)` | Calculator!E41, Data!B1, Data!D45 |
| 29 | Calculator | H42 | VISIBLE_OUTPUT | 0 | `=IF(E42= ChoiceName,Data!D46,0)` | Calculator!E42, Data!B1, Data!D46 |
| 30 | Calculator | H43 | VISIBLE_OUTPUT | 0 | `=IF(E43= ChoiceName,Data!D48,0)` | Calculator!E43, Data!B1, Data!D48 |
| 31 | Calculator | H44 | VISIBLE_OUTPUT | 0 | `=IF(E44= ChoiceName,Data!D47,0)` | Calculator!E44, Data!B1, Data!D47 |
| 32 | Calculator | H52 | VISIBLE_OUTPUT | 0 | `=E52` | Calculator!E52 |
| 33 | Calculator | H53 | VISIBLE_OUTPUT | 0 | `=E53` | Calculator!E53 |
| 34 | Calculator | H54 | VISIBLE_OUTPUT | 0 | `=E54` | Calculator!E54 |
| 35 | Calculator | H55 | VISIBLE_OUTPUT | 0 | `=E55` | Calculator!E55 |
| 36 | Calculator | H56 | VISIBLE_OUTPUT | 0 | `=E56` | Calculator!E56 |
| 37 | Calculator | H57 | VISIBLE_OUTPUT | 0 | `=E57` | Calculator!E57 |
| 38 | Calculator | H59 | VISIBLE_OUTPUT | 0 | `=E59` | Calculator!E59 |
| 39 | Calculator | H60 | VISIBLE_OUTPUT | 0 | `=E60` | Calculator!E60 |
| 40 | Calculator | H63 | VISIBLE_OUTPUT | 0 | `=SUM(H41:H43)+SUM(H52:H57)+SUM(H59:H60)` | Calculator!H41, Calculator!H42, Calculator!H43, Calculator!H52, Calculator!H53, Calculator!H54 (+5 more) |
| 41 | Calculator | J4 | VISIBLE_OUTPUT | 0 | `=VLOOKUP($C$4,Data!$C$5:$G$12,C6,FALSE)` | Calculator!C4, Calculator!C6, Data!C10, Data!C11, Data!C12, Data!C5 (+36 more) |
| 42 | Calculator | J5 | VISIBLE_OUTPUT | 0 | `=F16+F30+F50` | Calculator!F16, Calculator!F30, Calculator!F50 |
| 43 | Calculator | J6 | VISIBLE_OUTPUT | 0 | `=J4-J5` | Calculator!J4, Calculator!J5 |
| 44 | Calculator | J17 | VISIBLE_OUTPUT | 0 | `=H41+H42+H43+E52+E53+E54+E55+E56+E57+E59+E60` | Calculator!E52, Calculator!E53, Calculator!E54, Calculator!E55, Calculator!E56, Calculator!E57 (+5 more) |
| 45 | Calculator | J19 | VISIBLE_OUTPUT | 0 | `=J18-J17` | Calculator!J17, Calculator!J18 |
| 46 | Calculator | K4 | VISIBLE_OUTPUT | 0 | `=VLOOKUP($C$4,Data!$C$5:$G$12,C7,FALSE)` | Calculator!C4, Calculator!C7, Data!C10, Data!C11, Data!C12, Data!C5 (+36 more) |
| 47 | Calculator | K5 | VISIBLE_OUTPUT | 0 | `=SUM(G6:G7)+SUM(G9:G10)+SUM(G13:G14)+SUM(G19:G21)+SUM(G24:G25)+SUM(G31:G35)+SUM(G40:G46)+G38` | Calculator!G10, Calculator!G13, Calculator!G14, Calculator!G19, Calculator!G20, Calculator!G21 (+18 more) |
| 48 | Calculator | K6 | VISIBLE_OUTPUT | 0 | `=K4-K5` | Calculator!K4, Calculator!K5 |
| 49 | Calculator | K7 | VISIBLE_OUTPUT | 0 | `=IF(J7= ChoiceName,Data!D53,0)` | Calculator!J7, Data!B1, Data!D53 |
| 50 | Calculator | K8 | VISIBLE_OUTPUT | 0 | `=IF(J8= ChoiceName,Data!D54,0)` | Calculator!J8, Data!B1, Data!D54 |
| 51 | Calculator | K9 | VISIBLE_OUTPUT | 0 | `=IF(J9= ChoiceName,Data!D55,0)` | Calculator!J9, Data!B1, Data!D55 |
| 52 | Calculator | K10 | VISIBLE_OUTPUT | 0 | `=SUM(K7:K9)` | Calculator!K7, Calculator!K8, Calculator!K9 |
| 53 | Calculator | K11 | VISIBLE_OUTPUT | 0 | `=K5` | Calculator!K5 |
| 54 | Calculator | K12 | VISIBLE_OUTPUT | 0 | `=K10+K4` | Calculator!K10, Calculator!K4 |
| 55 | Calculator | K13 | VISIBLE_OUTPUT | 0 | `=K12-K11` | Calculator!K11, Calculator!K12 |
| 56 | Calculator | L4 | VISIBLE_OUTPUT | 0 | `=VLOOKUP($C$4,Data!$C$5:$G$12,C8,FALSE)` | Calculator!C4, Calculator!C8, Data!C10, Data!C11, Data!C12, Data!C5 (+36 more) |
| 57 | Data | D6 | HIDDEN_DEP_OF_VISIBLE | 0 | `=Calculator!J5*90%` | Calculator!J5 |
| 58 | Data | D37 | HIDDEN_DEP_OF_VISIBLE | 0 | `=(Calculator!E28*0.38%)*4` | Calculator!E28 |
| 59 | Data | D38 | HIDDEN_DEP_OF_VISIBLE | 0 | `=(Calculator!E28*0.15%)*4` | Calculator!E28 |
| 60 | Data | D40 | HIDDEN_DEP_OF_VISIBLE | 0 | `=Calculator!E29*0.5%` | Calculator!E29 |
| 61 | Data | D52 | HIDDEN_ALTERNATIVE | 0 | `=((E51*0.82%)*F51)*2.1` | Data!E51, Data!F51 |
| 62 | Data | E51 | HIDDEN_DEP_OF_VISIBLE | 0 | `=Calculator!E48` | Calculator!E48 |
| 63 | Data | F51 | HIDDEN_DEP_OF_VISIBLE | 0 | `=Calculator!E49` | Calculator!E49 |
| 64 | Data | F77 | HELPER_TEST_ORPHAN | 99999 | `=E77 - VLOOKUP($E77, Conveyance, 1, TRUE)` | Data!E77, Data!F82, Data!F83, Data!F84, Data!F85, Data!F86 (+15 more) |
| 65 | Data | G77 | HELPER_TEST_ORPHAN | 5710 | `=VLOOKUP($E77, Conveyance, 2, TRUE)` | Data!E77, Data!F82, Data!F83, Data!F84, Data!F85, Data!F86 (+15 more) |
| 66 | Data | H77 | HELPER_TEST_ORPHAN | 0 | `=VLOOKUP($E77, Conveyance, 3, TRUE)` | Data!E77, Data!F82, Data!F83, Data!F84, Data!F85, Data!F86 (+15 more) |
| 67 | Data | I51 | HIDDEN_DEP_OF_VISIBLE | 0 | `=E51*D51/100` | Data!D51, Data!E51 |
| 68 | Data | I52 | HIDDEN_DEP_OF_VISIBLE | 0 | `=F51` | Data!F51 |
| 69 | Data | I53 | HIDDEN_DEP_OF_VISIBLE | 0 | `=PV(I50, I52, -I51, 0, 0)` | Data!I50, Data!I51, Data!I52 |
| 70 | Data | I55 | HIDDEN_ALTERNATIVE | -296686 | `=I53-I54` | Data!I53, Data!I54 |
| 71 | Data | I77 | HELPER_TEST_ORPHAN | 0 | `=VLOOKUP($E77, Conveyance, 4, TRUE)` | Data!E77, Data!F82, Data!F83, Data!F84, Data!F85, Data!F86 (+15 more) |
| 72 | Data | J77 | HELPER_ERROR_TEST | #DIV/0! | `=ROUNDUP(F77/I77,  0)` | Data!F77, Data!I77 |
| 73 | Data | K77 | HELPER_ERROR_TEST | #DIV/0! | `=H77*J77 +G77` | Data!G77, Data!H77, Data!J77 |
| 74 | Data | K78 | HELPER_ERROR_TEST | #DIV/0! | `=VLOOKUP($E77, Conveyance, 3, TRUE)  *  ROUNDUP((E77 - VLOOKUP($E77, Conveyance, 1, TRUE))/VLOOKUP($E77, Conveyance, 4, TRUE),  0)   + VLOOKUP($E77, Conveyance, 2, TRUE)` | Data!E77, Data!F82, Data!F83, Data!F84, Data!F85, Data!F86 (+15 more) |
| 75 | Sheet1 | C5 | HIDDEN_ALTERNATIVE | 2221408 | `=E4*(1+$C$2)` | Sheet1!C2, Sheet1!E4 |
| 76 | Sheet1 | C6 | HIDDEN_ALTERNATIVE | 2467326.751232 | `=E5*(1+$C$2)` | Sheet1!C2, Sheet1!E5 |
| 77 | Sheet1 | C7 | HIDDEN_ALTERNATIVE | 2740469.6919003874 | `=E6*(1+$C$2)` | Sheet1!C2, Sheet1!E6 |
| 78 | Sheet1 | C8 | HIDDEN_ALTERNATIVE | 3043850.648672528 | `=E7*(1+$C$2)` | Sheet1!C2, Sheet1!E7 |
| 79 | Sheet1 | C9 | HIDDEN_ALTERNATIVE | 3380817.090883172 | `=E8*(1+$C$2)` | Sheet1!C2, Sheet1!E8 |
| 80 | Sheet1 | C10 | HIDDEN_ALTERNATIVE | 3755087.0661123027 | `=E9*(1+$C$2)` | Sheet1!C2, Sheet1!E9 |
| 81 | Sheet1 | C11 | HIDDEN_ALTERNATIVE | 4170790.2246791995 | `=E10*(1+$C$2)` | Sheet1!C2, Sheet1!E10 |
| 82 | Sheet1 | C12 | HIDDEN_ALTERNATIVE | 4632513.385712086 | `=E11*(1+$C$2)` | Sheet1!C2, Sheet1!E11 |
| 83 | Sheet1 | C13 | HIDDEN_ALTERNATIVE | 5145351.147563958 | `=E12*(1+$C$2)` | Sheet1!C2, Sheet1!E12 |
| 84 | Sheet1 | C14 | HIDDEN_ALTERNATIVE | 5714962.101003879 | `=E13*(1+$C$2)` | Sheet1!C2, Sheet1!E13 |
| 85 | Sheet1 | C15 | HIDDEN_ALTERNATIVE | 6347631.265433413 | `=E14*(1+$C$2)` | Sheet1!C2, Sheet1!E14 |
| 86 | Sheet1 | C16 | HIDDEN_ALTERNATIVE | 7050339.437041954 | `=E15*(1+$C$2)` | Sheet1!C2, Sheet1!E15 |
| 87 | Sheet1 | C17 | HIDDEN_ALTERNATIVE | 7830840.214080247 | `=E16*(1+$C$2)` | Sheet1!C2, Sheet1!E16 |
| 88 | Sheet1 | C18 | HIDDEN_ALTERNATIVE | 8697745.549139788 | `=E17*(1+$C$2)` | Sheet1!C2, Sheet1!E17 |
| 89 | Sheet1 | D4 | HIDDEN_ALTERNATIVE | 16600 | `=C4*$D$2` | Sheet1!C4, Sheet1!D2 |
| 90 | Sheet1 | D5 | HIDDEN_ALTERNATIVE | 18437.6864 | `=C5*$D$2` | Sheet1!C5, Sheet1!D2 |
| 91 | Sheet1 | D6 | HIDDEN_ALTERNATIVE | 20478.8120352256 | `=C6*$D$2` | Sheet1!C6, Sheet1!D2 |
| 92 | Sheet1 | D7 | HIDDEN_ALTERNATIVE | 22745.898442773214 | `=C7*$D$2` | Sheet1!C7, Sheet1!D2 |
| 93 | Sheet1 | D8 | HIDDEN_ALTERNATIVE | 25263.960383981983 | `=C8*$D$2` | Sheet1!C8, Sheet1!D2 |
| 94 | Sheet1 | D9 | HIDDEN_ALTERNATIVE | 28060.78185433033 | `=C9*$D$2` | Sheet1!C9, Sheet1!D2 |
| 95 | Sheet1 | D10 | HIDDEN_ALTERNATIVE | 31167.222648732113 | `=C10*$D$2` | Sheet1!C10, Sheet1!D2 |
| 96 | Sheet1 | D11 | HIDDEN_ALTERNATIVE | 34617.55886483736 | `=C11*$D$2` | Sheet1!C11, Sheet1!D2 |
| 97 | Sheet1 | D12 | HIDDEN_ALTERNATIVE | 38449.861101410315 | `=C12*$D$2` | Sheet1!C12, Sheet1!D2 |
| 98 | Sheet1 | D13 | HIDDEN_ALTERNATIVE | 42706.41452478085 | `=C13*$D$2` | Sheet1!C13, Sheet1!D2 |
| 99 | Sheet1 | D14 | HIDDEN_ALTERNATIVE | 47434.18543833219 | `=C14*$D$2` | Sheet1!C14, Sheet1!D2 |
| 100 | Sheet1 | D15 | HIDDEN_ALTERNATIVE | 52685.339503097326 | `=C15*$D$2` | Sheet1!C15, Sheet1!D2 |
| 101 | Sheet1 | D16 | HIDDEN_ALTERNATIVE | 58517.81732744822 | `=C16*$D$2` | Sheet1!C16, Sheet1!D2 |
| 102 | Sheet1 | D17 | HIDDEN_ALTERNATIVE | 64995.97377686605 | `=C17*$D$2` | Sheet1!C17, Sheet1!D2 |
| 103 | Sheet1 | D18 | HIDDEN_ALTERNATIVE | 72191.28805786025 | `=C18*$D$2` | Sheet1!C18, Sheet1!D2 |
| 104 | Sheet1 | E4 | HIDDEN_ALTERNATIVE | 1983400 | `=C4-D4` | Sheet1!C4, Sheet1!D4 |
| 105 | Sheet1 | E5 | HIDDEN_ALTERNATIVE | 2202970.3136 | `=C5-D5` | Sheet1!C5, Sheet1!D5 |
| 106 | Sheet1 | E6 | HIDDEN_ALTERNATIVE | 2446847.9391967743 | `=C6-D6` | Sheet1!C6, Sheet1!D6 |
| 107 | Sheet1 | E7 | HIDDEN_ALTERNATIVE | 2717723.7934576143 | `=C7-D7` | Sheet1!C7, Sheet1!D7 |
| 108 | Sheet1 | E8 | HIDDEN_ALTERNATIVE | 3018586.688288546 | `=C8-D8` | Sheet1!C8, Sheet1!D8 |
| 109 | Sheet1 | E9 | HIDDEN_ALTERNATIVE | 3352756.3090288416 | `=C9-D9` | Sheet1!C9, Sheet1!D9 |
| 110 | Sheet1 | E10 | HIDDEN_ALTERNATIVE | 3723919.843463571 | `=C10-D10` | Sheet1!C10, Sheet1!D10 |
| 111 | Sheet1 | E11 | HIDDEN_ALTERNATIVE | 4136172.665814362 | `=C11-D11` | Sheet1!C11, Sheet1!D11 |
| 112 | Sheet1 | E12 | HIDDEN_ALTERNATIVE | 4594063.524610676 | `=C12-D12` | Sheet1!C12, Sheet1!D12 |
| 113 | Sheet1 | E13 | HIDDEN_ALTERNATIVE | 5102644.733039177 | `=C13-D13` | Sheet1!C13, Sheet1!D13 |
| 114 | Sheet1 | E14 | HIDDEN_ALTERNATIVE | 5667527.915565547 | `=C14-D14` | Sheet1!C14, Sheet1!D14 |
| 115 | Sheet1 | E15 | HIDDEN_ALTERNATIVE | 6294945.925930316 | `=C15-D15` | Sheet1!C15, Sheet1!D15 |
| 116 | Sheet1 | E16 | HIDDEN_ALTERNATIVE | 6991821.619714506 | `=C16-D16` | Sheet1!C16, Sheet1!D16 |
| 117 | Sheet1 | E17 | HIDDEN_ALTERNATIVE | 7765844.240303381 | `=C17-D17` | Sheet1!C17, Sheet1!D17 |
| 118 | Sheet1 | E18 | HIDDEN_ALTERNATIVE | 8625554.261081928 | `=C18-D18` | Sheet1!C18, Sheet1!D18 |
| 119 | Sheet1 | F1 | HIDDEN_ALTERNATIVE | 242452.27770492126 | `=SUM(F4:F18)` | Sheet1!F10, Sheet1!F11, Sheet1!F12, Sheet1!F13, Sheet1!F14, Sheet1!F15 (+9 more) |
| 120 | Sheet1 | F4 | HIDDEN_ALTERNATIVE | 15090.90909090909 | `=D4/(1+$F$2)^B4` | Sheet1!B4, Sheet1!D4, Sheet1!F2 |
| 121 | Sheet1 | F5 | HIDDEN_ALTERNATIVE | 15237.757355371898 | `=D5/(1+$F$2)^B5` | Sheet1!B5, Sheet1!D5, Sheet1!F2 |
| 122 | Sheet1 | F6 | HIDDEN_ALTERNATIVE | 15386.034586946353 | `=D6/(1+$F$2)^B6` | Sheet1!B6, Sheet1!D6, Sheet1!F2 |
| 123 | Sheet1 | F7 | HIDDEN_ALTERNATIVE | 15535.754690781509 | `=D7/(1+$F$2)^B7` | Sheet1!B7, Sheet1!D7, Sheet1!F2 |
| 124 | Sheet1 | F8 | HIDDEN_ALTERNATIVE | 15686.931707336169 | `=D8/(1+$F$2)^B8` | Sheet1!B8, Sheet1!D8, Sheet1!F2 |
| 125 | Sheet1 | F9 | HIDDEN_ALTERNATIVE | 15839.579813695558 | `=D9/(1+$F$2)^B9` | Sheet1!B9, Sheet1!D9, Sheet1!F2 |
| 126 | Sheet1 | F10 | HIDDEN_ALTERNATIVE | 15993.713324900826 | `=D10/(1+$F$2)^B10` | Sheet1!B10, Sheet1!D10, Sheet1!F2 |
| 127 | Sheet1 | F11 | HIDDEN_ALTERNATIVE | 16149.3466952915 | `=D11/(1+$F$2)^B11` | Sheet1!B11, Sheet1!D11, Sheet1!F2 |
| 128 | Sheet1 | F12 | HIDDEN_ALTERNATIVE | 16306.494519860955 | `=D12/(1+$F$2)^B12` | Sheet1!B12, Sheet1!D12, Sheet1!F2 |
| 129 | Sheet1 | F13 | HIDDEN_ALTERNATIVE | 16465.17153562513 | `=D13/(1+$F$2)^B13` | Sheet1!B13, Sheet1!D13, Sheet1!F2 |
| 130 | Sheet1 | F14 | HIDDEN_ALTERNATIVE | 16625.39262300452 | `=D14/(1+$F$2)^B14` | Sheet1!B14, Sheet1!D14, Sheet1!F2 |
| 131 | Sheet1 | F15 | HIDDEN_ALTERNATIVE | 16787.172807219653 | `=D15/(1+$F$2)^B15` | Sheet1!B15, Sheet1!D15, Sheet1!F2 |
| 132 | Sheet1 | F16 | HIDDEN_ALTERNATIVE | 16950.527259700088 | `=D16/(1+$F$2)^B16` | Sheet1!B16, Sheet1!D16, Sheet1!F2 |
| 133 | Sheet1 | F17 | HIDDEN_ALTERNATIVE | 17115.471299507204 | `=D17/(1+$F$2)^B17` | Sheet1!B17, Sheet1!D17, Sheet1!F2 |
| 134 | Sheet1 | F18 | HIDDEN_ALTERNATIVE | 17282.020394770778 | `=D18/(1+$F$2)^B18` | Sheet1!B18, Sheet1!D18, Sheet1!F2 |
