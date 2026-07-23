# 02 — Formula Manifest Reference

The full 134-row formula manifest is not duplicated here — it lives at
`RECOVERY_GATE5B2C_HANDOFF/02_FORMULA_MANIFEST_134.md` and was treated as authoritative
throughout this gate (fingerprint-verified — see `01_WORKBOOK_FINGERPRINT_RECONCILIATION.md`).

## Class totals (unchanged from the handoff bundle)

| Class | Count | Implemented? |
| --- | --- | --- |
| `VISIBLE_OUTPUT` | 56 | Yes — every one reproduced in `EstateCalculatorEngine` and returned in `EstateCalculatorOutput` |
| `HIDDEN_DEP_OF_VISIBLE` | 9 | Yes — reproduced as internal engine logic (never exposed as a standalone API field) |
| `HIDDEN_ALTERNATIVE` | 62 | No — inventoried, deliberately not implemented (see `06_QUIRKS_PRESERVED.md` Q2) |
| `HELPER_TEST_ORPHAN` | 4 | No — scaffolding, not implemented |
| `HELPER_ERROR_TEST` | 3 | No — `#DIV/0!` scaffolding, not implemented |
| **Total** | **134** | |

## Manifest row → engine method traceability

Every method in `WillApp.Server/Calculator/LineItems/*.cs` and `WillApp.Server/Calculator/EstateCalculatorEngine.cs`
carries a comment naming the exact workbook cell and formula it reproduces, e.g.:

```csharp
// Calculator!F30 (manifest #4 VISIBLE_OUTPUT):
// =IF(AND(E30="Yes", E28>0),
//      IF(E28 < Data!F83, Data!G82,
//         VLOOKUP(E28,Conveyance,3,TRUE) * ROUNDUP((E28 - VLOOKUP(E28,Conveyance,1,TRUE)) / VLOOKUP(E28,Conveyance,4,TRUE), 0)
//           + VLOOKUP(E28,Conveyance,2,TRUE)),
//      0)
public static decimal Conveyancing(EstateCalculatorInput input, EstateCalculatorRulesetSnapshot ruleset)
```

This lets any reviewer jump from a manifest row directly to the implementing method and back.
See `04_ENGINE_ARCHITECTURE.md` for the full file-by-file map.
