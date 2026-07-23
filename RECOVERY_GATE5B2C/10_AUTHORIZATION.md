# 10 — Authorization

## No new privileged role

`EstateCalculatorController` authorizes entirely through the existing `IRecordAuthorizationService`
chain — no new role, no new claim type, no bypass of Keycloak.

## `[Authorize]` — Calculate

`Calculate` requires only a valid authenticated session ([Authorize] at the controller level). It
performs no record-level check because it touches no customer- or matter-scoped data — it's a
pure function of (input, active ruleset). Verified live: an unauthenticated request returns 401;
an authenticated request with no further authorization returns 200 (see `19_BROWSER_ACCEPTANCE.md`).

## Record authorization — Save / Get / List

`IRecordAuthorizationService` gained one new method:

```csharp
Task<bool> CanAccessEstateCalculationSnapshotAsync(long snapshotId, CancellationToken cancellationToken);
```

Implemented in `RecordAuthorizationService.cs` using the exact same shape as every other
`CanAccessXAsync` method in the file: authorized if the caller is the snapshot's own `CreatedBy`,
or owns/is assigned the linked Customer or Estate Matter (whichever is present), or has
`ManageAll`.

`Save` and `List` reuse the *existing* `CanAccessCustomerAsync`/`CanAccessEstateMatterAsync`
methods against the request's `CustomerId`/`EstateMatterId` — no duplication of authorization
logic.

## Verified behaviour (live, against a real Keycloak-issued JWT and a real Postgres database)

| Scenario | Expected | Observed |
| --- | --- | --- |
| `Calculate` with no `Authorization` header | 401 | 401 |
| `Calculate` with a valid token | 200 | 200 |
| `Save` with neither `CustomerId` nor `EstateMatterId` | 400 | 400 |
| `Save` with a `CustomerId` the caller can access | 200, snapshot persisted | 200, `id: 1` |
| `Get` for a snapshot the caller cannot access (or that doesn't exist) | 403 | 403 |
| `List?customerId=` for an accessible customer | 200, correct rows | 200, 1 row |

The `Get`-on-nonexistent-ID case returning 403 rather than 404 is deliberate and consistent with
the codebase's existing pattern (e.g. `CanAccessChecklistItemAsync`): the authorization check runs
first and a nonexistent record simply never authorizes, so the controller never reaches the
`NotFound()` branch. This avoids leaking record-existence information to an unauthorized caller —
the same behaviour every other `CanAccessXAsync`-gated endpoint in the app already has.

## Synthetic-data note

All customer/account data used to exercise authorization live was synthetic: a dedicated Keycloak
test user (`gate5b2c-test-user`, created for this gate only) and a synthetic `Customer` row
(`Synthetic Customer`, `synthetic.customer@example.local`) inserted directly into the disposable
test database. See `20_SECURITY_AND_SYNTHETIC_DATA.md`.
