# 11 — API Endpoints

Base route: `RouteProvider.EstateCalculator` = `/api/EstateCalculator`
(`Will-Server-master/WillApp.Server/Shared/Providers/RouteProvider.cs`). Action names come from
`EndpointProvider.EstateCalculator` (same file's sibling `EndpointProvider.cs`), following the
codebase's existing `nameof`-const convention exactly.

| Method | Route | Auth | Body / Query | Response |
| --- | --- | --- | --- | --- |
| `POST` | `/api/EstateCalculator/Calculate` | `[Authorize]` only | `EstateCalculatorInput` | `200 EstateCalculatorOutput` |
| `POST` | `/api/EstateCalculator/Save` | `[Authorize]` + record auth on `CustomerId`/`EstateMatterId` | `EstateCalculatorSaveRequest` | `200 EstateCalculatorSnapshotResponse` / `400` / `403` |
| `GET` | `/api/EstateCalculator/Get?snapshotId=` | `[Authorize]` + record auth on the snapshot | — | `200 EstateCalculatorSnapshotResponse` / `403` / `404` |
| `GET` | `/api/EstateCalculator/List?customerId=&estateMatterId=` | `[Authorize]` + record auth on whichever ID is present | — | `200 EstateCalculatorSnapshotListItem[]` / `400` |

## Controller structure

`EstateCalculatorController.cs` follows `EstateMatterController.cs`'s exact constructor-injection
pattern (`IApplicationDbContext`, `ICurrentUserService`, `IRecordAuthorizationService`,
`ILogger<T>`), the same `ApiResponseHandler.BadRequest`/`ServerError` helpers for error responses,
and the same `Forbid()`/`Unauthorized()`/`NotFound()` conventions as every other controller in
the app.

## What `Calculate` does NOT do

- Does not persist anything.
- Does not require a `CustomerId` or `EstateMatterId`.
- Does not accept a client-supplied output — there is no output parameter, only `EstateCalculatorInput`.

## What `Save` does

1. Validates at least one of `CustomerId`/`EstateMatterId` is present.
2. Authorizes against whichever is present.
3. Loads the active (non-retired), highest-version `ESTATE_FEE_V1` ruleset.
4. **Recomputes** the output server-side from `request.Input` — never trusts a client output.
5. Persists an insert-only `EstateCalculationSnapshot` row with the actor from `ICurrentUserService`.

Full request/response evidence (real Keycloak JWT, real Postgres) is in `19_BROWSER_ACCEPTANCE.md`.
