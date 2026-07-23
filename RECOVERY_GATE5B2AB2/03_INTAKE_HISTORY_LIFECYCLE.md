# Customer Intake History — Full Lifecycle

## Starting point

Before this gate, `customer_intake_history` (added in Gate 5B2AB) only recorded four of the six
required events: `Submit` and `Reopen` wrote rows; `UpdateDraft` conditionally wrote a
"fields changed" row for edits made after a prior submission. `CreateDraft` and
`ValidateForReview` wrote nothing.

## What was added

All writes live in `Will-Server-master/WillApp.Server/Controllers/WillIntake/WillIntakeController.cs`.
The actor is always `_currentUserService.AccountId` (resolved from the authenticated
`ClaimsPrincipal`) — never a client-supplied value; `WillIntakeCreateRequest` has no
`ActorAccountId`/`ActorDisplayName` field for a caller to set.

| Event | Method | Status added this gate |
| --- | --- | --- |
| `DraftCreated` | `CreateDraft` | **New** — writes `PreviousStatus = null, NewStatus = Draft, ChangeSummary = "Draft created."` |
| `ReadyForReview` | `ValidateForReview` | **New** — writes only on the success path (validation passed and the record was actually in Draft), `ChangeSummary = "Moved to Ready for Review."` |
| `Submitted` | `Submit` | Already existed; **label change** — distinguishes first submission from resubmission (see below) |
| `Reopened` | `Reopen` | Already existed, unchanged — `ChangeSummary = "Reopened for editing."` |
| `UpdatedAfterReopen` | `UpdateDraft` | Already existed as a conditional "fields changed" write; **guard fixed** (see below) |
| `Resubmitted` | `Submit` | **New** — same insert path as `Submitted`, different label |

### Submitted vs. Resubmitted

`Submit` now checks whether a prior `Submitted` event exists for the customer before writing:

```csharp
var hasBeenSubmittedBefore = await _context.CustomerIntakeHistory
    .AnyAsync(h => h.CustomerId == customer.Id && h.NewStatus == IntakeStatusSubmitted, cancellationToken);
...
ChangeSummary = hasBeenSubmittedBefore ? "Resubmitted." : "Submitted."
```

Both cases still insert a brand-new row — the label only changes which text is recorded, never at
the cost of overwriting the original submission event (still append-only).

## A regression found and fixed during this gate

`UpdateDraft`'s guard for "is this a post-submission edit that needs a change-summary row" used to
read:

```csharp
var hasEverBeenSubmitted = await _context.CustomerIntakeHistory
    .AnyAsync(h => h.CustomerId == customer.Id, cancellationToken);
```

This was correct **before** `CreateDraft` wrote history, because the first-ever history row for a
customer could previously only come from `Submit` or `Reopen`. Once `CreateDraft` started writing
a `DraftCreated` row immediately on creation, this check became true right away — meaning every
ordinary pre-submission draft edit would be misclassified as a "post-submission edit" and log a
spurious `"Fields changed: ..."` row.

This was caught by live testing against the running stack (not by the existing test suite, which
only exercises the controller via source-text assertions) — see the live evidence below, where a
first update did produce a spurious summary before the fix, and a second update after the fix did
not.

**Fix:** narrowed the guard to check specifically for a prior `Submitted` event:

```csharp
var hasEverBeenSubmitted = await _context.CustomerIntakeHistory
    .AnyAsync(h => h.CustomerId == customer.Id && h.NewStatus == IntakeStatusSubmitted, cancellationToken);
```

Regression test added: `PreSubmissionDraftEditsDoNotWriteAFieldsChangedHistoryRow` in
`RecoveryGate5B2AB2Tests.cs`.

## Live evidence — full six-event lifecycle

Exercised against the live shared recovery stack with a real authenticated user
(`juan-paul`), synthetic customer id 9 (`GateB2AB2 Synthetic`):

1. `POST /api/WillIntake/CreateDraft` → history row: `Draft created.`
2. `PUT /api/WillIntake/UpdateDraft` (pre-submission edit) → **before the fix**: spuriously wrote
   a `Fields changed: ...` row (id 7 below). This row remains in the test customer's history as
   evidence of the bug; it predates the fix being deployed.
3. `POST /api/WillIntake/ValidateForReview` → history row: `Moved to Ready for Review.`
4. `POST /api/WillIntake/Submit` → history row: `Submitted.`
5. `PUT /api/WillIntake/UpdateDraft` (second pre-submission-style edit, run **after** the fix was
   rebuilt and redeployed) → correctly wrote **no** new history row (confirmed no id 9 appeared
   between requests).
6. `POST /api/WillIntake/Reopen` → history row: `Reopened for editing.`
7. `PUT /api/WillIntake/UpdateDraft` (edit after reopen — genuine post-submission edit) → history
   row: `Fields changed: Occupation.`
8. `POST /api/WillIntake/Submit` (second time) → history row: `Resubmitted.`

Full `GET /api/WillIntake/History?intakeId=9` response after all of the above (newest first):

```
id=12  Draft      -> Submitted        "Resubmitted."
id=11  Draft      -> Draft            "Fields changed: Occupation."
id=10  Submitted  -> Draft            "Reopened for editing."
id=9   Draft      -> Submitted        "Submitted."
id=8   Draft      -> ReadyForReview   "Moved to Ready for Review."
id=7   Draft      -> Draft            "Fields changed: Title, Initial, IDNumber, ..." (pre-fix artifact)
id=6   (none)     -> Draft            "Draft created."
```

Every row includes `actorAccountId` (resolved to `actorDisplayName`), `occurredAt`, and a
`previousStatus`/`newStatus` pair. All six required event types are present.

## Other Task 5 requirements — verified

- **Client cannot submit the actor.** `WillIntakeCreateRequest.cs` has no `ActorAccountId` or
  `ActorDisplayName` field. The controller never assigns `ActorAccountId` from `request.*`.
- **History endpoint requires authorization.** `History` calls
  `_recordAuthorization.CanAccessCustomerAsync` before returning anything (same pattern as every
  other endpoint on this controller). Verified live: a disposable second Keycloak user got `403`
  from `GET /api/WillIntake/History?intakeId=9`.
- **Cross-user history access returns 403.** Confirmed above.
- **Ordinary application paths cannot update/delete history.** No `.Update(` or `.Remove(` call on
  `_context.CustomerIntakeHistory` exists anywhere in the controller (test:
  `CustomerIntakeHistoryIsInsertOnlyWithNoUpdateOrDeletePath`, pre-existing from Gate 5B2AB,
  still passing).
- **Repeated submission produces a new event, not an overwrite.** Confirmed live — `id=9`
  (`Submitted.`) and `id=12` (`Resubmitted.`) are two distinct rows.

## Tests

`RecoveryGate5B2AB2Tests.cs` adds: `CreateDraftWritesADraftCreatedHistoryRow`,
`ValidateForReviewWritesAReadyForReviewHistoryRow`,
`SubmitDistinguishesFirstSubmissionFromResubmissionInTheChangeSummary`,
`PreSubmissionDraftEditsDoNotWriteAFieldsChangedHistoryRow`,
`EveryLifecycleWriteResolvesTheActorFromTheAuthenticatedUserNeverFromTheRequestBody`,
`AllSixLifecycleEventsWriteAnAppendOnlyHistoryRowSomewhereInTheController`.
