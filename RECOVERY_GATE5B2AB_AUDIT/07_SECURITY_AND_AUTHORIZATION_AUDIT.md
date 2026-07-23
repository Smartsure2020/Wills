# 07 — Security and Authorization Audit

## Gate 4A/4B protections preserved

Static verification against `Will-Server-master/WillApp.Server/Program.cs`,
`Security/RecordAuthorizationService.cs`, and the two new controllers:

| Protection | Status |
| --- | --- |
| OIDC / JWKS | Preserved — bearer configured against Keycloak's JWKS endpoint via the Gate 4A wiring in `Program.cs`. |
| Issuer validation | Preserved. |
| Audience/AZP validation | Preserved. |
| Signature validation | Preserved. |
| Lifetime validation | Preserved. |
| CORS | Preserved — the Gate 4A CORS policy still allow-lists recovery client origin only. |
| Safe error surface | Preserved — every new endpoint routes catch-all failures through `ApiResponseHandler.ServerError(..., HttpContext.TraceIdentifier)`. |
| Request/correlation IDs | Preserved — `HttpContext.TraceIdentifier` is threaded into 5xx responses and into `ChecklistItemHistory.CorrelationId`. |
| Customer record authorization | Preserved — every write path calls `CanAccessCustomerAsync`. |
| Document authorization | Preserved — `LinkDocument` calls `CanAccessDocumentAsync`. |
| Flow authorization | Preserved — inherited paths untouched. |
| Account authorization | Preserved — inherited paths untouched. |

## New endpoints — per-endpoint check

### `WillIntakeController`

| Endpoint | AuthZ | Concurrency | Actor source | Notes |
| --- | --- | --- | --- | --- |
| `POST /intake/draft` | `[Authorize]`, self-owned creation (`AssignedTo` set from `_currentUserService.AccountId`) | N/A on create | `_currentUserService.AccountId` | Full mandatory validation deferred to submit path — draft accepts sparse data by design |
| `GET /intake/{id}` | `CanAccessCustomerAsync(intakeId)` | N/A | N/A | Returns detail DTO; auth precedes load |
| `GET /intake/list` | `[Authorize]` + `CanManageAllAsync` gate on projection | N/A | N/A | List projects only `{Id, FirstName, LastName, IntakeStatus, DateCreated}` — no PII |
| `PUT /intake/{id}` | `CanAccessCustomerAsync` | Optional `RowVersion` check when supplied | `_currentUserService.AccountId` | Rejects updates when status is `Submitted` unless reopened |
| `POST /intake/{id}/validate-review` | `CanAccessCustomerAsync` | N/A | N/A | Read-only validation preview |
| `POST /intake/{id}/submit` | `CanAccessCustomerAsync` | `RowVersion` | `_currentUserService.AccountId` (stored on `SubmittedBy`) | Sets `SubmittedAt = DateTime.Now` |
| `POST /intake/{id}/reopen` | `CanAccessCustomerAsync` | `RowVersion` | `_currentUserService.AccountId` | Toggles status back to `Draft` |

### `EstateMatterController`

| Endpoint | AuthZ | Concurrency | Actor source |
| --- | --- | --- | --- |
| `POST /estate/create` | `CanAccessCustomerAsync(customerId)` | Duplicate guard via `ConfirmDuplicate` | `_currentUserService.AccountId` |
| `GET /estate/{id}` | `CanAccessEstateMatterAsync(id)` | N/A | N/A |
| `GET /estate/list` | `[Authorize]` + `CanManageAllAsync` gate | N/A | N/A |
| `POST /estate/{id}/assign` | `CanManageAllAsync` (privileged) | `RowVersion` | `_currentUserService.AccountId` |
| `POST /estate/{id}/close` | `CanAccessEstateMatterAsync` | `RowVersion` | `_currentUserService.AccountId` |
| `POST /estate/{id}/reopen` | `CanAccessEstateMatterAsync` | `RowVersion` | `_currentUserService.AccountId` |
| `POST /estate/item/{id}/transition` | `CanAccessChecklistItemAsync(id)` | `RowVersion` on the item | `_currentUserService.AccountId` |
| `GET /estate/item/{id}/history` | `CanAccessChecklistItemAsync(id)` | N/A | N/A |
| `POST /estate/item/{id}/link-document` | `CanAccessChecklistItemAsync` + `CanAccessDocumentAsync` + customer-match check | N/A | N/A |

## Vulnerability class checks

| Class | Result |
| --- | --- |
| **IDOR** (insecure direct object references) | Not exploitable via new endpoints — each object-by-ID surface first authorizes via the appropriate `CanAccess*Async`. Verified per-endpoint above. |
| **Mass assignment / over-posting** | Request DTOs (`WillIntakeCreateRequest`, `EstateMatterCreateRequest`, `ChecklistItemTransitionRequest`, `EstateMatterAssignRequest`, `LinkChecklistDocumentRequest`) do NOT expose `CreatedBy`, `AssignedTo`, `SubmittedBy`, `ActorAccountId`, `Status` transitions the state machine forbids, or PKs. Actors and audit fields are always set server-side from the authenticated principal. |
| **Missing authorization** | Every new endpoint carries `[Authorize]` at controller level plus at least one `IRecordAuthorizationService` call before touching data. |
| **Sensitive list projections** | New list endpoints project safe subsets. Confirmed. |
| **Raw exception exposure** | `try/catch` in every mutating controller path returns `ApiResponseHandler.ServerError(...)` with `HttpContext.TraceIdentifier` — the exception itself is logged, not returned. |
| **Logging of sensitive fields** | Log statements verified: `_logger.LogError(e, "Will intake draft creation failed for account {AccountId}...")` — logs the account id, not SA ID number/income/donor/family fields. Same pattern for Estate Matter. |
| **Duplicate transaction submission** | `EstateMatterController.Create` explicitly refuses when an open matter exists unless `ConfirmDuplicate` is set. `WillIntakeController.UpdateDraft` guards via `RowVersion`. |
| **Stale update loss** | `RowVersion` compare in all update paths returns 409 on mismatch. |
| **Client-supplied audit actors** | Rejected structurally — request DTOs have no field for them. |
| **Unbounded collection sizes** | `WillIntakeCreateRequest.Children` is a `List<ChildRequest>` with no cap. This is intentional (0..n children per prompt) but could be exploited to inflate a request. Recommended enhancement (not applied in this gate): enforce a reasonable server-side cap (e.g. 20). Flagged in `14_REMAINING_LIMITATIONS.md`. |
| **Invalid foreign-key IDs** | Lookup FKs are validated via `LookupsAreValidAsync` in `WillIntakeController` before insert. `EstateMatterController.Create` fails with a 500-safe error if the referenced template row is missing. |
| **Unsafe deletion cascades** | None added — all FKs use RESTRICT (see `06_SCHEMA_AND_MIGRATION_AUDIT.md`). |

## Pre-existing security concerns (NOT introduced by 5B2A/5B2B)

### Inherited `CustomerDto` PII leak

`Controllers/Customers/Queries/AllCustomers/AllCustomerController.cs` returns
`PaginatedList<CustomerDto>` and `CustomerDto` includes:

- `IDNumber` (South African ID number — PII per Part D "broad customer lists do not include ID
  numbers, income, donor data, family detail or wishes")
- `MonthlyIncome`
- `DateOfBirth`
- `RegisteredDonor`
- `WillDonate`

This surface predates Claude's Gate 5B2A/5B2B work (it appears in the pre-Claude tree at
`8c7d214` and earlier). The two new list surfaces Claude added (`WillIntakeController.List`,
`EstateMatterController.List`) already use minimal projections and do not leak these fields.

**Recommendation for a separate audit gate**: replace `AllCustomerController`'s response
DTO with a projection that omits `IDNumber`, `MonthlyIncome`, `DateOfBirth`, `RegisteredDonor`,
and `WillDonate`, and reserve those fields for the detail endpoint under
`CanAccessCustomerAsync` authorization. Do NOT change this in the 5B2AB conformance audit as
it affects an inherited endpoint and its downstream client pages.

### Container network egress

Documented in `RECOVERY_GATE5B2B/12_REMAINING_LIMITATIONS.md`. Recorded here as an unresolved
staging blocker only; not touched in this gate to avoid breaking current development.

## External integration boundaries

Confirmed local-only for the recovery environment:

- No production Keycloak host in configuration; `.env.recovery.local` uses the local
  `keycloak:8080` service.
- `RecoveryStorageService` is a no-op file service — AWS S3 is not wired.
- No SMTP endpoint configured; mail templates exist but no send path is invoked.
- `identity-manager` is not enabled.

## Verdict

No security regression introduced by Gate 5B2A or Gate 5B2B. All previously-hardened protections
remain in place. One pre-existing inherited PII leak is flagged as out of scope for this audit
but should be scheduled.
