# Gate 5B2B -- Authorization

## New checks

`IRecordAuthorizationService` / `RecordAuthorizationService`
(`Will-Server-master/WillApp.Server/Security/`) gain two methods, following the exact pattern of
the existing `CanAccessFlowControlAsync`/`CanAccessFlowItemAsync`:

- `CanAccessEstateMatterAsync(estateMatterId, ct)` -- true if the current account is the matter's
  `AssignedOwner`, its `CreatedBy`, the linked Customer's `AssignedTo`/`CreatedBy`, or has
  `Account.ManageAll`.
- `CanAccessChecklistItemAsync(checklistInstanceItemId, ct)` -- walks
  item -> `ChecklistInstance` -> `EstateMatter` -> `Customer` and applies the same rule. Because
  the check always resolves authorization from the *owning Estate Matter's customer*, supplying a
  bare checklist-item ID for a matter you cannot access is denied even though the ID itself
  reveals nothing about the matter -- this is the mechanism that stops checklist-item ID
  substitution from bypassing matter-level authorization.

## Where each check is applied

| Endpoint | Check |
|---|---|
| `Create` | `CanAccessCustomerAsync` (creating a matter is an action on the customer) |
| `Get` | `CanAccessEstateMatterAsync` |
| `List` | Scoped query filter (`AssignedOwner`/`CreatedBy`/`Customer.AssignedTo`/`Customer.CreatedBy`) unless `CanManageAllAsync` |
| `AssignOwner` | `CanManageAllAsync` (privileged role only -- see below) |
| `Close` / `Reopen` | `CanAccessEstateMatterAsync` (shared `SetMatterStatusAsync` helper) |
| `TransitionItem` | `CanAccessChecklistItemAsync` |
| `ItemHistory` | `CanAccessChecklistItemAsync` |
| `LinkDocument` | `CanAccessChecklistItemAsync` **and** `CanAccessDocumentAsync` (both the item and the document must be authorized, and the document's `CustomerId` is cross-checked against the matter's customer) |

## Privileged-role gate on assignment

Per the gate's Task 8 requirement ("assignment changes require an appropriate role"),
`AssignOwner` checks `CanManageAllAsync` specifically, not merely
`CanAccessEstateMatterAsync` -- an ordinary user who can view/act on a matter cannot reassign its
owner; only a `ManageAll` account can.

## What is NOT independently role-gated

`TransitionItem`'s optional `AssignedTo` field (assigning a *checklist item*, distinct from the
matter-level owner) is settable by anyone who already passes `CanAccessChecklistItemAsync`. This
was a deliberate scope choice for this gate -- item-level assignment is treated as part of normal
day-to-day progression of the checklist, not a privileged action like reassigning the matter's
owner-of-record. This is documented here rather than silently assumed.

## History cannot be edited or deleted

No controller action, and no code path anywhere in this gate, updates or removes a
`ChecklistItemHistory` row -- see `04_STATUS_AND_HISTORY.md`.

## Tests

`RecoveryGate5B2BTests.cs` asserts (via source inspection, matching the existing
`RecoveryGate5B2ATests.cs` convention):
- Every Estate Matter / checklist-item endpoint gates on the correct authorization call before
  touching data, and `Forbid()` is present.
- The authorization service's checklist-item check walks all the way up to the matter's customer.
- `AssignOwner` specifically requires `CanManageAllAsync`.
