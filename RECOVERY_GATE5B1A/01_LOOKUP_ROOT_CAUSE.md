# Lookup Root Cause

## Findings

| Lookup | Route/query | Root cause in a fresh recovery database | Demo treatment |
|---|---|---|---|
| Country | `GET /api/Data/Countries` / `CountriesListQuery` | The table is empty. The route and query path exist. The previous form defaulted to country ID `160`, which is not a valid fresh-recovery row. | One opt-in row: `9001`, `South Africa (Recovery demo only)`. |
| Marital status | `GET /api/Data/MaritalStatuses` / `DropdownListQuery` | The table is empty. The route and query path exist, but the previous form did not expose a useful empty or failure state. | Four opt-in rows: `9011` to `9014`, each labelled as recovery demo data. |
| Relation type | `GET /api/Data/RelationTypes` / `DropdownListQuery` | The table is empty. The previous form defaulted to relation type `1`, which is not a valid fresh-recovery row. | Four opt-in rows: `9021` to `9024`, each labelled as recovery demo data. |
| Wishes | `GET /api/Data/Wishes` / `DropdownListQuery` | The table is empty. The current customer model has a single `WishesId`; the management workbook has several wish concepts and the final representation is unresolved. | One placeholder row: `9031`, `Not specified - pending management decision`. |

The read paths are protected by the existing authenticated API policy. The create command now verifies submitted lookup IDs exist and returns an invalid-lookup failure before persistence. Existing record-level authorization was not weakened.

## Non-goals

The fixture labels do not establish approved country master data, tariff data, legal rules, wishes semantics, spouse rules, child rules or executor rules. No production seed path was added.
