# 03 — Gate 5B1A / 5B1A.1 Regression Audit

The 5B1A demo readiness and 5B1A.1 customer-create repair (`b3b7df0`, `22228dd`, `8c7d214`) put
in place the recovery-only demo lookup seed, the FlowType-1 seed, and the corrected
relation-type validation. This section verifies Gate 5B2A/5B2B did not undo any of that.

## Recovery-only lookup fixtures

`DataAccess/Recovery/RecoveryDemoLookupCatalog.cs` still owns Countries, MaritalStatuses,
RelationTypes, and Wishes. `RecoveryDatabaseBootstrap.SeedDemoLookupRowsAsync` still gates
those seeds on **both** `environment.IsEnvironment("Recovery")` **and**
`RecoveryDemoLookupCatalog.IsEnabled(configuration)`:

```csharp
if (environment.IsEnvironment("Recovery") && RecoveryDemoLookupCatalog.IsEnabled(configuration))
{
    await SeedDemoLookupRowsAsync(context);
}
```

Result: **Preserved.** The seed will not run in Staging/Production, and won't run in Recovery
either unless the explicit enable flag is set.

## Idempotence

`SeedDemoLookupRowsAsync` checks for each lookup by either `Id` OR `Description` before insert
— safe against re-runs with any drift on either key. `SeedChecklistTemplateV1Async` is guarded
on `(Code, Version)` and returns early if the template exists.

Result: **Preserved.**

## No production lookup seed path introduced

Nothing in Gate 5B2A or Gate 5B2B added a `SeedProductionLookupRows` or equivalent. The only
seed method that runs unconditionally is `SeedTechnicalRowsAsync`, which seeds FlowType 1,
AccountType 2, and the recovery admin account when `WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID` is set.
These technical rows are not customer/family/wish data.

Result: **Preserved.**

## FlowType ID 1 present

`RecoveryDatabaseBootstrap.SeedTechnicalRowsAsync`:

```csharp
if (!await context.FlowType.AnyAsync(c => c.Id == 1))
{
    context.FlowType.Add(new FlowType { Id = 1, Description = "Recovery customer setup" });
}
```

Result: **Preserved.** This is the exact repair from `22228dd fix: repair local wills customer creation`.

## Relation-type validation

Reviewed `WillIntakeController.LookupsAreValidAsync` and companion helpers plus
`Controllers/Customers/Commands/AddCustomer/...` — both flows resolve the set of relation-type
IDs referenced by the submitted relations, `.Distinct().ToListAsync()` from the database, and
compare set membership. This is the corrected form (per-ID existence), not the pre-repair
`AllAsync` shortcut that returned true only when every row happened to match a predicate.

Result: **Preserved.**

## Atomic customer + family transaction

Both `WillIntakeController.CreateDraft`, `WillIntakeController.UpdateDraft`, and the inherited
`AddCustomer` command wrap their multi-table writes in
`BeginTransactionAsync` / `CommitAsync` / `RollbackAsync` inside a `try/catch`.

Result: **Preserved.**

## Safe error surface

- Invalid lookup IDs → `ApiResponseHandler.BadRequest(...)` returning 400 with the field name
  and no raw exception content.
- Unexpected failures → `ApiResponseHandler.ServerError("Unable to ...",
  HttpContext.TraceIdentifier)` — the client sees a request ID, not the exception message.
- Raw DB exceptions never reach the client: `catch` blocks log the exception and return
  `ApiResponseHandler.ServerError(...)`.

Result: **Preserved.**

## Duplicate submission guard

`EstateMatterController.Create` refuses to create a second open Estate Matter for the same
customer unless `ConfirmDuplicate = true`. `WillIntakeController.CreateDraft` is per-user (the
draft is owned by the authenticated account) and doesn't have a natural uniqueness key to
enforce at that stage, which matches the "draft can be saved while incomplete" rule.

Result: **Preserved.**

## Form values retained on API failure

Client pages hold their own `Request` model in component state and only navigate away on a
successful response — verified in `WillIntakePage.razor.cs` (submit handler restores error text
into the same page state, no reset).

Result: **Preserved.**

## Duplicate submitted relation-type IDs

The 5B1A.1 repair required that duplicate submitted relation-type IDs cannot cause a false
validation failure. `WillIntakeController` calls `.Distinct()` before the set-membership
lookup, so a request posting `[9021, 9021]` will validate as if it had posted `[9021]`.

Result: **Preserved.** Explicitly test-covered by `RecoveryGate5B2ATests` behavioural tests
against `WillIntakeValidator`.

## Authentication and cross-user access

Every 5B2A and 5B2B endpoint carries `[Authorize]` at the controller level. Every read/write
path other than the initial `CreateDraft` (which self-owns the new record) consults
`IRecordAuthorizationService`. Cross-user substitution attempts return `Forbid()` — verified
in `RecordAuthorizationService`.

Result: **Preserved.**

## Overall

No regression detected in the 5B1A / 5B1A.1 protections. All approved behaviour still ships.
