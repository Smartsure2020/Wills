# Gate 5B2B -- Status, Date/By Who, History & Concurrency

## Approved status model

Exactly three statuses on `ChecklistInstanceItem.Status`
(`WillApp.Server.DataAccess.Enums.ChecklistItemStatus`): `ToDo = 0` (initial), `Done = 1`,
`NotApplicable = 2`. No `InProgress` state exists or is planned for this gate.
`RecoveryGate5B2BTests.ChecklistItemStatusEnumHasExactlyThreeStatesAndNoInProgress` pins this.

## Date and By Who

- `StatusDate` -- the effective date for the current status/action; defaults to the transition's
  request time (`EffectiveDate ?? DateTime.UtcNow` in `EstateMatterController.TransitionItem`) but
  callers may supply a specific effective date.
- `ActorAccountId` -- always set from the authenticated `ICurrentUserService.AccountId`, **never**
  from the request body. The client-facing "By Who" label resolves this ID to a display name
  (`FirstName LastName`, falling back to `Email`) via `EstateMatterController.ResolveAccountNamesAsync`
  and exposes both `ActorAccountId` (authoritative) and `ActorDisplayName` (resolved) on the
  response DTO, so the UI shows a name while history stays keyed by ID.

## No persisted progress-summary column (deliberate deviation)

The gate brief lists an "overall progress summary" field on `ChecklistInstance`. This
implementation deliberately does **not** persist one: progress is always computed from the
instance's `ChecklistInstanceItem.Status` values at read time
(`ChecklistProgressCalculator.Calculate`, called from `EstateMatterController.Get`/`.List`). A
cached summary column would need updating in lock-step with every transition and history write,
and any bug in that synchronization would silently desync the displayed progress from the actual
item statuses -- a data-integrity risk this gate treats as unacceptable for a checklist that
exists specifically to be audited. Item-level statuses are the single source of truth.

## History (append-only, never overwritten)

Every call to `TransitionItem` inserts exactly one `ChecklistItemHistory` row inside the same
transaction as the item update (`PreviousStatus`, `NewStatus`, `ActorAccountId`, `OccurredAt`,
`Notes`, `CorrelationId = HttpContext.TraceIdentifier`). No code path updates or deletes an
existing history row (`RecoveryGate5B2BTests.TransitionItemAlwaysWritesAHistoryRowAndNeverUpdatesExistingHistory`).
`GET /EstateMatter/ItemHistory` returns the full ordered history for one item, resolving actor
display names the same way as above, and is itself authorization-gated through
`CanAccessChecklistItemAsync` (see `05_AUTHORIZATION.md`).

## Completion-field handling on transitions

- Moving **to** `Done` stamps `CompletedAt` with the transition's effective date
  (`ChecklistTransitionValidator.ShouldStampCompletedAt`).
- Moving **away from** `Done` (or to any other status) clears `CompletedAt` to `null` -- consistent
  clearing rather than stale leftover data, matching the "clear or consistently preserve
  completion fields" requirement.
- Moving **to** `NotApplicable` requires a non-empty `NotApplicableReason`
  (`ChecklistTransitionValidator.Validate`); moving away from `NotApplicable` clears the reason.

## Optimistic concurrency

`ChecklistInstanceItem.RowVersion` (starts at 1) is checked against the client-supplied
`RowVersion` on every `TransitionItem` call; a mismatch returns `409 Conflict` with a
human-readable message before any write happens, and a successful transition increments
`RowVersion`. `EstateMatter.RowVersion` follows the identical pattern for `AssignOwner` /
`Close` / `Reopen`.
