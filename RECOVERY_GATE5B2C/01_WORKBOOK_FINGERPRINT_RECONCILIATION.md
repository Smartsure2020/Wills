# 01 — Workbook Fingerprint Reconciliation

The Cowork handoff bundle (`RECOVERY_GATE5B2C_HANDOFF/01_WORKBOOK_FINGERPRINT.md`) recorded the
workbook's SHA-256 from a read-only sandbox copy. Before trusting any of that bundle's analysis,
this gate recomputed the hash directly against the authoritative external file.

## Recomputation

```
sha256sum "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\management-requirements\Estate Fees Calculator - Presenting Tool.xlsx"
```

| | |
| --- | --- |
| Handoff bundle SHA-256 | `daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df` |
| Recomputed against authoritative external file | `daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df` |
| **Match** | **Yes** |

Since the hashes match, the handoff bundle's formula manifest, dependency graph, and quirk
inventory were trusted as authoritative for this gate — no re-extraction was necessary.

## Structural re-verification

Also re-extracted directly via Excel COM (read-only, against a temp copy — see
`15_EXCEL_COM_PARITY_HARNESS.md` for the discipline used throughout this gate) to confirm every
Data-sheet constant the ruleset needed, since the handoff bundle's formula manifest documented
formulas and cell references but not every raw constant value in tabular form:

- Advert / master fee / vehicle / firearm / property / business / provision tariffs (`Data!D16`–`D50`)
- EOP extender values (`Data!D53`, `D54`, `E54`, `D55`) — confirming `D54 = 107724` and the decoy
  `E54 = 107726` are genuinely different values, as the handoff bundle's § C decision states
- Trust config (`Data!D51 = 0.82`, `Data!I50 = -0.0211436041688439…`)
- The full plan table (`Data!C5:G12`, all 8 plans × MIB/ILB/EOP/GAP)
- The full conveyancing band table (`Data!F82:I86`, 5 bands × lower-bound/base-fee/increment-fee/increment-value)
- `Calculator!C6/C7/C8 = 2/4/5` (the plan VLOOKUP column indexes, confirming ILB at index 3 is skipped)
- `Data!B1 = "Yes"` (ChoiceName)

All values matched the handoff bundle's dependency-graph documentation and are recorded verbatim
in `Will-Server-master/WillApp.Server/DataAccess/Recovery/EstateCalculatorRulesetV1Catalog.cs`
with a `SourceCell` annotation on every tariff row.

## Result

No structural drift. No re-extraction of the formula manifest was required. Proceeded directly to
implementation using the handoff bundle's analysis as authoritative.
