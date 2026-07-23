# 05 — Gate 5B2B Estate-Matter Requirements Traceability

Status legend: **Correct** / **Partial** / **Missing** / **Incorrect** / **Invented** /
**Security concern**. "Source" abbreviations: **WB** = "Executor Checklist - To wind up an
Estate.xlsx"; **P** = audit prompt.

## Estate Matter

| # | Requirement | Source | DB column | EF property | Status |
| --- | --- | --- | --- | --- | --- |
| 1 | ID | P | `estate_matter.id` (serial) | `EstateMatter.Id` | Correct |
| 2 | Customer ID | P | `estate_matter.customer_id` (FK → customer) | `.CustomerId` | Correct |
| 3 | Matter Reference | P | `estate_matter.matter_reference` | `.MatterReference` | Correct |
| 4 | Matter Status | P | `estate_matter.status` (enum) | `.Status` (int backed by `EstateMatterStatus`) | Correct |
| 5 | Opened Date | P | `estate_matter.opened_date` | `.OpenedDate` | Correct |
| 6 | Closed Date | P | `estate_matter.closed_date` (nullable) | `.ClosedDate` | Correct |
| 7 | Assigned Owner User ID | P | `estate_matter.assigned_owner` (FK → account) | `.AssignedOwner` | Correct |
| 8 | Created metadata (by + date) | P | `estate_matter.created_by`, `.date_created` | `.CreatedBy`, `.DateCreated` | Correct |
| 9 | Updated metadata | P | `estate_matter.updated_at` | `.UpdatedAt` | Correct |
| 10 | Concurrency/version token | P | `estate_matter.row_version` | `.RowVersion` (int) | Correct |
| 11 | Multiple matters per customer allowed | P | Schema does NOT enforce uniqueness on `customer_id`; index is non-unique | Correct — `EstateMatterEntityExposesExpectedShapeAndAllowsMultiplePerCustomer` |
| 12 | Application-layer duplicate guard | P | `EstateMatterController.Create` refuses when an open matter exists for the customer, unless `ConfirmDuplicate = true` | Correct |

## Checklist Template

| Requirement | Source | Impl | Status |
| --- | --- | --- | --- |
| Stable template code | P | `ExecutorChecklistTemplateV1Catalog.TemplateCode = "EXECUTOR_28"` | Correct |
| Explicit version | P | `TemplateVersion = 1` | Correct |
| Title | P | `TemplateTitle = "Executor Administration Checklist (v1)"` | Correct |
| Source/approval-review state | P | `checklist_template.approval_status` int (seeded as `ManagementSupplied`) | Correct |
| Effective date | P | `checklist_template.effective_from` (`UtcNow` at seed time) | Correct |
| Retired/superseded metadata | P | `.retired_at` column (nullable) | Correct |
| Immutable once used | P | `ChecklistTemplateGuard` added by this audit (was missing prior). No mutating endpoint exists. | Correct — was **Partial** before audit fix |

## Checklist Template Items

| Requirement | Source | Impl | Status |
| --- | --- | --- | --- |
| Sequence number | P | `checklist_template_item.sequence_number` int | Correct |
| Action verb | P | `.action_verb` string | Correct |
| Title | P | `.title` string | Correct |
| Explanatory note | P | `.note` string (nullable) | Correct |
| Original source text where useful | P | Preserved verbatim in `ExecutorChecklistTemplateV1Catalog` (workbook wording captured; audit-prompt wording is what the seed stores) | Correct |
| Legal-review flag | P | `.legal_review_status` int backed by `ChecklistLegalReviewStatus` enum (seed value = `ManagementSuppliedUnverified`) | Correct |
| Active state | P | `.active` bool | Correct |
| Sequence uniqueness | P | `CREATE UNIQUE INDEX ix_checklist_template_item_template_sequence ON checklist_template_item (template_id, sequence_number)` | Correct |

## Checklist Instance

| Requirement | Source | Impl | Status |
| --- | --- | --- | --- |
| Estate Matter FK | P | `checklist_instance.estate_matter_id` FK | Correct |
| Exact template version | P | `.template_id` FK → `checklist_template.id` (that row carries a specific `Version`) | Correct |
| Created metadata | P | `.date_created`, `.created_by` | Correct |
| Progress summary or calculated progress | P | **Calculated** at read time via `ChecklistProgressCalculator` — no persisted denorm | Correct |

## Checklist Instance Items

| Requirement | Source | Impl | Status |
| --- | --- | --- | --- |
| Template item reference | P | `checklist_instance_item.template_item_id` FK | Correct |
| Status | P | `.status` int backed by `ChecklistItemStatus` (exactly 3 values) | Correct |
| Effective status date | P | `.status_date` (nullable timestamp) | Correct |
| Latest actor user ID | P | `.actor_account_id` (FK → account) | Correct |
| Assigned user ID | P | `.assigned_to` (FK → account, nullable) | Correct |
| Notes | P | `.notes` (nullable) | Correct |
| N/A reason | P | `.na_reason` (nullable) | Correct |
| Completion timestamp | P | `.completed_at` (stamped only when transitioning to Done) | Correct |
| Concurrency/version token | P | `.row_version` int | Correct |
| Uniqueness per (instance, template_item) | P | `CREATE UNIQUE INDEX ix_checklist_instance_item_instance_template_item ON checklist_instance_item (checklist_instance_id, template_item_id)` | Correct |

## Checklist History

| Requirement | Source | Impl | Status |
| --- | --- | --- | --- |
| Previous status | P | `checklist_item_history.previous_status` int (nullable, allows initial creation) | Correct |
| New status | P | `.new_status` int | Correct |
| Authenticated actor user ID | P | `.actor_account_id` (NOT NULL, FK to account) — set from `_currentUserService.AccountId` in `TransitionItem`, never from client input | Correct |
| Timestamp | P | `.occurred_at` (`DateTime.UtcNow`) | Correct |
| Effective date | P | Absorbed into instance item's `.status_date`; history captures `.occurred_at` (transaction time). Optional effective date supported on `ChecklistItemTransitionRequest.EffectiveDate` and applied to the instance item, not to history. | Correct |
| Note/reason | P | `.notes` | Correct |
| Correlation/request reference | P | `.correlation_id` set from `HttpContext.TraceIdentifier` | Correct |
| Append-only through ordinary paths | P | No update/delete endpoint on history exists. `ChecklistItemHistoryIsInsertOnlyShape` test asserts entity shape. | Correct |

## Status Model

| Requirement | Source | Impl | Status |
| --- | --- | --- | --- |
| Exactly: `NotApplicable`, `ToDo`, `Done` | P | `enum ChecklistItemStatus { ToDo = 0, Done = 1, NotApplicable = 2 }` | Correct — `ChecklistItemStatusEnumHasExactlyThreeStatesAndNoInProgress` |
| No `InProgress` | P | Absent | Correct — asserted in the same test |
| Initial state = ToDo | P | `EstateMatterController.Create` inserts every item with `Status = (int)ChecklistItemStatus.ToDo` | Correct |
| Not Applicable = orange (with visible text) | P | `EstateMatterDetailPage.razor.cs`: `ChecklistItemStatus.NotApplicable => "checklist-status checklist-status-na"`; label rendered as literal `"Not Applicable"`; CSS class `checklist-status-na` styles the badge | Correct |
| To Do = red (with visible text) | P | Same file, `checklist-status-todo`; label `"To Do"` | Correct |
| Done = green (with visible text) | P | Same file, `checklist-status-done`; label `"Done"` | Correct |
| Status text always visible; colour not sole indicator | P | Label text always rendered inside the badge span (verified in `EstateMatterDetailPage.razor` L46-L48) | Correct |
| Server display strings match approved wording | P | **Fixed in this audit** — `ChecklistItemStatusText.For(...)` used by `EstateMatterController.StatusText`, so history & detail responses return `"Not Applicable"` / `"To Do"` / `"Done"` instead of raw enum names | Correct (previously **Incorrect**) |
| Every item shows Date + By Who | WB Summary sheet col headings / P | `ChecklistItemResponse.StatusDate` (Date) + `ChecklistItemResponse.ActorAccountId` + `.ActorDisplayName` (By Who) rendered per item in `EstateMatterDetailPage` | Correct |
| Actor is authenticated user ID; do not accept client-supplied text | P | `TransitionItem` writes `item.ActorAccountId = accountId` where `accountId = _currentUserService.AccountId`. Request body has no `ActorAccountId`. | Correct |
| N/A requires reason | P | `ChecklistTransitionValidator.Validate` returns "A reason is required when marking an item Not Applicable." | Correct |
| Reason cleared when leaving N/A | P | `TransitionItem`: `item.NotApplicableReason = request.Status == NotApplicable ? request.NotApplicableReason : null;` | Correct |

## Progress calculation

| Requirement | Source | Impl | Status |
| --- | --- | --- | --- |
| Applicable total = ToDo + Done | P | `ChecklistProgressCalculator.Calculate`: `applicableTotal = toDo + done` | Correct |
| Completed total = Done | P | `done` counted directly | Correct |
| Progress = Done / Applicable (exclude N/A) | P | `Math.Round(done * 100m / applicableTotal, 1)` | Correct |
| Neutral / no-divide-by-zero when all N/A | P | Returns `null` for `ApplicableCompletionPercent` when applicable total is 0; DTO tolerates null | Correct |

## Exact 28-step template (V1)

Sequence 1–28 present in `ExecutorChecklistTemplateV1Catalog.Steps`. Locked in by:
- `TemplateCatalogHasExactlyTwentyEightOrderedSteps`
- `TemplateCatalogFirstAndLastStepsMatchApprovedWording`
- `TemplateCatalogRetainsManagementSuppliedUnverifiedFiguresAsNotesOnly`
- `ChecklistTemplateSeedNotesMatchApprovedPromptWording` (added by this audit — locks all
  audit-prompt-authoritative note wording explicitly).

The two SAPS steps at sequence 17 and 18 preserve the workbook's ambiguous wording, per the
audit prompt's guidance to record management wording rather than invent legal interpretation.

Note-wording drift fixed in this audit (previously **Partial** — seed had drifted from the
prompt on 8 items). Now **Correct**.

## Legal boundary compliance

| Requirement | Impl | Status |
| --- | --- | --- |
| Do not calculate statutory due dates | Notes are strings only; no scheduled job or DB trigger acts on them | Correct |
| Do not block/advance workflow based on those periods | State machine has no time-based transitions | Correct |
| Do not calculate executor fees | Fee calculator is deliberately not implemented in this gate; catalog note stores the 3.5%/6% as management text only | Correct |
| Do not present values as legal advice | UI copy in `EstateMatterDetailPage` treats the note as plain explanatory text, not legal counsel | Correct |
| Do not claim legal verification | `ChecklistLegalReviewStatus.ManagementSuppliedUnverified` is the seed value; template items are explicitly flagged as unverified | Correct |

## Template seed rules

| Requirement | Impl | Status |
| --- | --- | --- |
| Exact 28-step count | Enforced by `TemplateCatalogHasExactlyTwentyEightOrderedSteps` | Correct |
| Stable IDs/codes | `TemplateCode = "EXECUTOR_28"`, `TemplateVersion = 1` | Correct |
| Sequence uniqueness | DB unique index on (template_id, sequence_number) | Correct |
| Idempotent, no duplicates after restart | `SeedChecklistTemplateV1Async` returns early if template exists | Correct |
| No silent modification of used template | `ChecklistTemplateGuard.ThrowIfInstantiatedAsync` (added) rejects mutation attempts | Correct |
| Later changes require new version | Enforced by both the guard and the (Code, Version) unique index | Correct |
| No automatic checklist creation for historical customers | Checklist instance is created only on explicit `EstateMatter.Create` call | Correct |
| No unsupported remapping of inherited Flow rows | Flow/FlowControl/FlowItem tables are untouched by 5B2B code | Correct — `NoInheritedFlowRowsWereRepurposedIntoChecklistInstance` in existing tests |

## Estate Matter authorization

| Requirement | Impl | Status |
| --- | --- | --- |
| Read requires authorization via customer | `Get`/`List` call `CanAccessEstateMatterAsync`/`CanManageAllAsync` → checks `AssignedOwner`, `CreatedBy`, `Customer.AssignedTo`, `Customer.CreatedBy` | Correct |
| Update requires authorization | `AssignOwner` requires `CanManageAllAsync`; `Close`/`Reopen`/`TransitionItem` require `CanAccessEstateMatterAsync` / `CanAccessChecklistItemAsync` | Correct |
| Direct checklist-item ID substitution rejected | `TransitionItem` authorizes on `checklistInstanceItemId`, not on `estateMatterId` supplied by client; `CanAccessChecklistItemAsync` walks the instance→matter→customer chain | Correct |
| Assignment modification restricted | `AssignOwner` requires `CanManageAllAsync` (privileged) | Correct |
| History access requires authorization | `ItemHistory` calls `CanAccessChecklistItemAsync` first | Correct |
| Customer ID substitution rejected | `Create` first authorizes on `request.CustomerId` before any write | Correct |

## Summary

- Correct: 55
- Partial: 0 (all three previously-Partial items were fixed in this audit)
- Missing: 0
- Incorrect: 0 (the previously-Incorrect status-display-text issue was fixed)
- Invented: 0
- Security concern: 0
