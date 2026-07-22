# Gate 5B2A -- Workflow

## IntakeStatus State Machine

```
  +-------+     ValidateForReview     +----------------+
  | Draft | ------------------------> | ReadyForReview  |
  +-------+                          +----------------+
      |                                      |
      |            Submit                    |  Submit
      +------------------+------------------+
                         |
                         v
                   +-----------+
                   | Submitted |
                   +-----------+
                         |
                         |  Reopen
                         v
                   +-------+
                   | Draft  |
                   +-------+
```

## Transitions

| From | To | Trigger | Validation |
|------|----|---------|------------|
| Draft | ReadyForReview | ValidateForReview | ValidateForSubmission must pass |
| Draft | Submitted | Submit | ValidateForSubmission must pass |
| ReadyForReview | Submitted | Submit | ValidateForSubmission must pass |
| Submitted | Draft | Reopen | None |

## Optimistic Concurrency

- `RowVersion` is incremented on every update (draft save, status transition)
- Clients must send the current `RowVersion` with update/transition requests
- If the stored `RowVersion` does not match, the server returns HTTP 409 Conflict
- The client must re-fetch and retry

## Timestamps

- `UpdatedAt` -- set on every save or transition
- `SubmittedAt` -- set only when transitioning to Submitted
- `SubmittedBy` -- set to the authenticated user's identifier on Submit
