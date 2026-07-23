# Authorization Results

## Cross-user negative smoke (live)

A disposable second Keycloak user (`gate5b2ab2-second-user`, created via the master-realm admin
API, deleted afterward) was used to attempt access to the synthetic customer/matter created by
`juan-paul` during this gate:

| Endpoint | Result |
| --- | --- |
| `GET /api/WillIntake/Get?intakeId=9` | 403 |
| `GET /api/WillIntake/History?intakeId=9` | 403 |
| `GET /api/EstateMatter/Get?estateMatterId=3` | 403 |
| `POST /api/EstateMatter/TransitionItem` (item belonging to matter 3) | 403 |
| `GET /api/EstateMatter/ItemHistory?checklistInstanceItemId=57` | 403 |

All five returned `403 Forbidden`, not a partial render, 404, or 500 — confirming
`_recordAuthorization.CanAccessCustomerAsync` / `CanAccessEstateMatterAsync` /
`CanAccessChecklistItemAsync` are enforced by the live server for every code path this gate
touches, not just present in source.

Note: creating the second Keycloak user required setting an `email` on the account — Keycloak 26's
declarative user profile rejects a password grant with `"Account is not fully set up"` if only
`firstName`/`lastName` are set without an email, even with `requiredActions: []`. This refines the
prior Gate 5B2AB audit's note on the same topic (which didn't identify the missing field).

## PII exclusion (Task 1 / Item 1 regression check)

Re-confirmed live, not just by the pre-existing test:

```
GET /api/WillIntake/List ->
[{"id":9,"firstName":"GateB2AB2","lastName":"Synthetic","intakeStatus":2,"dateCreated":"..."}, ...]
```

Only `id, firstName, lastName, intakeStatus, dateCreated` are present. No `IDNumber`,
`MonthlyIncome`, donor flags, wishes, or family data.

## Smoker tri-state (Task 1 regression check)

`IsSmoker: null` was accepted through `UpdateDraft` and survived unchanged through
`ValidateForReview` and `Submit` on the live stack — confirms the nullable tri-state (not
answered / non-smoker / smoker) still holds end-to-end, not just at the entity level.

## Other-executor clearing (Task 1 regression check)

Unchanged in this gate; the existing server-side clearing logic in `ApplyRequestToCustomer`
(`WillIntakeController.cs`) was read but not modified. Still covered by
`RecoveryGate5B2ABTests.ServerClearsOtherExecutorDetailsWheneverNominationIsNotExplicitlyYes`,
which passed in the full 162-test run.

## Ready for Review persistence (Task 1 regression check)

Confirmed live: `POST /api/WillIntake/ValidateForReview` on a fully valid draft returned
`{"isValid":true,"errors":[]}` and the customer's `IntakeStatus` was persisted as `1`
(`ReadyForReview`) on the next `GET` — not just a validation-only response.
