# Gate 5B2B -- Test Results

## Test run

```
cd Will-Server-master/WillApp.Server.RecoveryTests
dotnet test --nologo -v quiet
```

Result: **119 total, 119 passed, 0 failed, 0 skipped** (Gate 3A + Gate 5B2A + Gate 5B2B, including
the follow-up CustomerProfilePage routing fix, combined in one test project/assembly).

`RecoveryGate5B2BTests.cs` contributes 35 of those 119 cases (30 from the original gate + 5 from
the routing fix below):

- **Template (6 tests)**: exactly 28 ordered steps; first/last step wording; the
  management-supplied day/rand/percentage figures are retained as plain note text (never
  computed); template code/version are stable; the bootstrap seed is guarded on `(Code, Version)`
  and runs after the migration but before demo-lookup seeding; no controller action exists that
  can update/remove a `ChecklistTemplate`/`ChecklistTemplateItem` row.
- **Migration (1 test)**: the SQL script is additive-only (`CREATE ... IF NOT EXISTS` throughout,
  no `DROP`).
- **Entity shape (4 tests)**: `EstateMatter` allows multiple rows per customer;
  `ChecklistInstanceItem` exposes status/date/actor/notes/concurrency; `ChecklistItemStatus` has
  exactly 3 members and no `InProgress`; `ChecklistItemHistory` is a plain insert-only shape.
- **Pure logic (7 tests)**: `ChecklistTransitionValidator` requires a reason for `NotApplicable`,
  allows `Done`/`ToDo` without one, rejects undefined status values, and only stamps
  `CompletedAt` for `Done`; `ChecklistProgressCalculator` excludes `NotApplicable` from the
  applicable denominator, returns `null` (not a divide-by-zero) when every item is
  `NotApplicable`, and handles an empty item list.
- **Controller (7 tests)**: all 8 endpoints exist behind `[Authorize]`; matter creation
  instantiates all 28 items inside one transaction with commit/rollback; the duplicate-open-matter
  conflict path exists; the actor ID on a transition is always taken from the authenticated
  account and never from the request body; `RowVersion` concurrency is enforced on transitions;
  history rows are only ever added, never updated/removed; `AssignOwner` requires
  `CanManageAllAsync`; no exception details are leaked to clients.
- **Authorization (3 tests)**: `IRecordAuthorizationService` exposes the two new checks;
  every Estate Matter / checklist-item endpoint gates on the correct check; the checklist-item
  check walks all the way up to the owning matter's customer (defeating ID substitution).
- **Client structural (6 tests)**: both pages exist with the right routes and required fields;
  the Refit interface exposes all 8 operations and is registered in `RegisterHttpLayer`; the nav
  menu links to `/estate/list`; `estate.css` is linked from `index.html` and defines all three
  status-colour classes.
- **Regression (2 tests)**: the generic Flow entities are untouched by this gate; `WillIntakeController`
  still exposes its Gate 5B2A endpoints.
- **CustomerProfilePage routing fix (5 tests)**: the "Create Estate Matter" button exists and is
  gated on `Customer.IntakeStatus == IntakeStatus.Submitted`; the old "Start Executor Flow" text
  is no longer present; existing Estate Matters for the customer are listed with working
  navigation; the click handler posts to `EstateMatterCreateRequest` and navigates via
  `_navigator.GoToEstateMatterDetail(response.Content)`; `StartExecutorFlow` and the server's
  `/api/Flow/CreateControl` endpoint are confirmed still present/untouched; `CustomerDto`
  (server + client) exposes the new `IntakeStatus` field used for gating.

## Regression fix required in an existing test

`RecoveryGate3ATests.EfModelContainsCompleteRecoveryTableSet` hard-codes the total EF table count
(it was 23 after Gate 5B2A). Adding 7 new tables is expected to change this count, so the
assertion was updated to `30` and the 7 new table names were added to its `expected` list --
this is a legitimate, expected bump for an additive gate, not a masked regression; the test still
fails loudly if any *unexpected* table appears or disappears.

## Build results

- **Server** (`dotnet build --no-incremental` on `WillApp.Server.csproj`): 0 errors, 82 warnings
  (72 pre-existing, 10 newly introduced -- all `CS8618` "non-nullable navigation property" on the
  new entity classes, the same long-standing pattern already present on every other entity in
  this codebase, e.g. `Customer.CreatedByAccount`). No new warning *category* was introduced.
- **Client** (`dotnet build --no-incremental` on `WillApp.Client.csproj`, RECOVERY_LOCAL
  configuration): originally 0 errors, 114 warnings, 0 from the new Estate Matter files. After
  the `CustomerProfilePage` routing fix: 0 errors, **115 warnings** (+1) -- the single new one is
  `CS8618` on the newly injected `_estateMatterRestService` property, the same long-standing
  pattern already present on every other injected service in that same file (e.g.
  `_componentService`, `_toastService`). No new warning *category* was introduced.

See `11_COMMANDS_RUN.md` for the exact commands and `12_REMAINING_LIMITATIONS.md` for what could
not be executed in this sandbox.
