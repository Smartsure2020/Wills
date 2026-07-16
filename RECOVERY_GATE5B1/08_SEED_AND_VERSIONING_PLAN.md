# Seed and Versioning Plan

## Current seed position

`DataAccess/Recovery/RecoveryDatabaseBootstrap.cs` seeds only the technical administrator account type and configured recovery administrator. It deliberately does not seed business rows. The EF model contains lookup and flow tables, but table existence is not business seed evidence.

| Management requirement | Current model/table | Current seed | Status | Planned versioning |
|---|---|---|---|---|
| Countries | `country` / `Country` | None in recovery bootstrap | Missing | Version only if citizenship catalogue changes; retain stable IDs or natural codes. |
| Marital statuses | `marital_status` / `MaritalStatus` | None | Missing | Seed approved labels with stable IDs and active/effective metadata if labels change. |
| Wishes | `wishes` / `Wishes` | None | Ambiguous | Model after MDR-10/MDR-12; version controlled choices if policy changes. |
| Relation types | `relation_type` / `RelationType` | None | Missing | Version role taxonomy or use stable codes; preserve historical role code on relation. |
| Calculation item types | `calculation_item_type` / `CalculationItemType` | None | Missing | Stable type codes; do not reinterpret old calculation items. |
| Tariff sets | No current entity | None | Missing | Immutable tariff set with owner, effective-from, effective-to, approval reference. |
| Plan types and values | No current entity | None | Missing | Immutable plan version with MIB/ILB/EOP/GAP values and authority/effective date. |
| Calculator formulas | No current entity | None | Missing | Formula/ruleset version linked to every saved calculation. |
| Executor checklist template | `flow_type`, `flow_control_item` generic tables | None | Missing | Immutable template version and ordered step records. |
| Flow types | `flow_type` / `FlowType` | None | Missing | Stable flow code, version/active status, approved purpose. |
| Flow control items | `flow_control_item` / `FlowControlItem` | None | Missing | Template-owned ordered steps; preserve explanatory text and source wording. |
| Document requirements | `document_template`, generic flow documents | None | Missing | Versioned evidence/document requirement linked to checklist step. |
| Legal thresholds/waiting periods | No current entity | None | Missing | Separate effective-dated rule set with legal/management approval reference. |

## Record attachment rules

- A saved calculation must retain `TariffSetVersionId`, `FormulaVersionId`, `PlanVersionId`, calculation timestamp and effective date used.
- A checklist instance must retain `ChecklistTemplateVersionId`, the estate/matter identity, creation actor/time, and immutable copies or stable references to its step definitions.
- Changes to seeds must be additive/versioned. Do not update historical rows in place merely because a tariff or legal threshold changed.
- Schema migrations and any data backfills are separate backlog items and require a reviewed mapping, rollback plan, and approval.
