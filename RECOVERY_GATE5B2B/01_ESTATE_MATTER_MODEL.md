# Gate 5B2B -- Estate Matter Data Model & Baseline Decision

## Baseline (TASK 1)

- Gate 5B2A commit `fde784612e2dca2bb9d040fbda3af5646ade42e9` exists on
  `recovery/gate-5b2a-will-intake`; the working tree was clean before this gate started (only the
  gate brief file was untracked).
- All 114 pre-existing recovery tests (Gate 3A + Gate 5B2A) pass.
- Current customer authorization model: a single `IRecordAuthorizationService` /
  `RecordAuthorizationService` (`Will-Server-master/WillApp.Server/Security/`) exposing
  `CanAccessCustomerAsync`, `CanAccessFlowControlAsync`, `CanAccessFlowItemAsync`,
  `CanAccessDocumentAsync`, `CanManageAllAsync`, each checking `AssignedTo`/`CreatedBy`/
  `Account.ManageAll`. Controllers call the relevant check before touching data and return
  `Forbid()` on failure.
- Current generic Flow/FlowItem infrastructure: `FlowType` -> `FlowControlItem` (template row per
  FlowType, `Abbreviation`/`Description`/`OrderBy`) -> `FlowControl` (instance, one per Customer +
  FlowType, `Completed` bool) -> `FlowItem` (instance row, `CheckedDate`/`CheckedBy`/`Applicable`
  bool, `OrderBy`).

## Decision: reuse, extend, or supersede? -> **Supersede (new dedicated tables)**

The inherited Flow/FlowControl/FlowItem shape is structurally close to a checklist (template row
-> instance row) but is unsuitable for Gate 5B2B's requirements, and forcing it in would violate
the gate's own instruction not to contort an unsuitable inherited model to save migration size:

| Requirement | Flow infra today | Gap |
|---|---|---|
| Versioned template | `FlowControlItem` has no version concept, one row set per `FlowType` | No template versioning at all |
| 3-state status (ToDo/Done/NotApplicable) with a written N/A reason | `FlowItem.Applicable` (bool) + `CheckedDate`/`CheckedBy` | No N/A reason field; status is really two overlapping booleans, not one 3-state field |
| Full audit history per transition | None | No history table; a status flip overwrites `CheckedDate`/`CheckedBy` in place |
| Optimistic concurrency | None (`FlowControl`/`FlowItem` have no row-version column) | Would need adding to shared tables used by will-drafting flows |
| Estate Matter as its own entity, multiple per Customer | `FlowControl` is 1:1 with `(CustomerId, FlowTypeId)` | No matter-level container; would need bolting an unrelated concept onto FlowControl |

Given these gaps, Estate Matter gets **new, dedicated tables** (below), and the existing
Flow/FlowControl/FlowControlItem/FlowItem/FlowItemDocument entities and their controllers are
**not modified** -- they remain exactly as Gate 5B2A left them, still serving the will-drafting
pipeline. See `RecoveryGate5B2BTests.cs::GenericFlowEntitiesAreUnmodifiedByThisGate`.

## New entities (`Will-Server-master/WillApp.Server/DataAccess/Entities/`)

```
Customer
  └── EstateMatter (many per Customer; no schema-level uniqueness constraint)
        └── ChecklistInstance (one per Matter, references a specific ChecklistTemplate version)
              └── ChecklistInstanceItem (28 rows; unique per (instance, template item))
                    ├── ChecklistItemHistory (append-only, one row per transition)
                    └── ChecklistItemDocument (optional link to an existing Document)

ChecklistTemplate (versioned, code + version unique)
  └── ChecklistTemplateItem (28 rows for v1; unique per (template, sequence))
```

Field-by-field shapes are defined in:
- `EstateMatter.cs`, `ChecklistTemplate.cs`, `ChecklistTemplateItem.cs`, `ChecklistInstance.cs`,
  `ChecklistInstanceItem.cs`, `ChecklistItemHistory.cs`, `ChecklistItemDocument.cs`
- EF Fluent configuration: `DataAccess/Configs/EstateMatterConfig.cs`,
  `ChecklistTemplateConfig.cs`, `ChecklistTemplateItemConfig.cs`, `ChecklistInstanceConfig.cs`,
  `ChecklistInstanceItemConfig.cs`, `ChecklistItemHistoryConfig.cs`,
  `ChecklistItemDocumentConfig.cs`
- Table/column name constants: `DataAccess/Npg/NpgTable.cs`, `NpgColumn.cs`
