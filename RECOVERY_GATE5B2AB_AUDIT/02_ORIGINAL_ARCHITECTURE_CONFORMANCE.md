# 02 — Original Architecture Conformance

## Framework and stack invariants (Part B non-negotiable boundaries)

| Boundary | Verified where | Status |
| --- | --- | --- |
| .NET 8 target framework | `Will-Server-master/WillApp.Server/WillApp.Server.csproj`, `willapp-client-master/WillApp.Client/WillApp.Client.csproj`, `Will-Server-master/WillApp.Server.RecoveryTests/WillApp.Server.RecoveryTests.csproj` all pin `<TargetFramework>net8.0`. | Preserved |
| Blazor WebAssembly client | `WillApp.Client.csproj` uses `Microsoft.AspNetCore.Components.WebAssembly`; new pages `WillIntakePage`, `EstateMatterDetailPage` are Razor components (.razor + .razor.cs) in the same project. | Preserved |
| ASP.NET Core Web API | New controllers `WillIntakeController`, `EstateMatterController` inherit `ControllerBase`, use `[ApiController]` + `[Route(RouteProvider.*)]` + `[Authorize]`. | Preserved |
| EF Core / Npgsql | New entities are wired through `IApplicationDbContext` with `EntityTypeConfiguration<T>` under `DataAccess/Configs/`. No dapper, no raw ADO. | Preserved |
| Keycloak JWT + record authorization | `[Authorize]` on every new controller; `IRecordAuthorizationService` is injected and consulted before every read/write path. | Preserved |
| PostgreSQL schema | Migrations are plain SQL under `DataAccess/Schema/`, executed additively; no new schema store (no MongoDB, no Redis for state). | Preserved |
| Docker recovery stack | `docker-compose.recovery.yml` unchanged in Claude's commits. | Preserved |
| No S3 in recovery | `S3/RecoveryStorageService.cs` present as inherited no-op replacement (never enabled in the recovery bootstrap path). | Preserved |
| No production email | Mail-template files unchanged by Claude; no SMTP wiring in the recovery bootstrap. | Preserved |

## Pattern conformance (existing command/query, ApiResponse)

- `WillIntakeController` uses `ApiResponseHandler.BadRequest`, `ApiResponseHandler.ServerError`
  with `HttpContext.TraceIdentifier` — same pattern used by the inherited controllers
  (`Controllers/Customers/Commands/AddCustomer/...`).
- `EstateMatterController` uses `Ok(...)`, `Conflict(new ApiErrorMessage(409, ...))`, and
  `Forbid()` — consistent with the inherited surface. `NotFound()` is used correctly for
  missing records rather than a synthetic 200.
- The historical `IDbQuery<>`/`IDbCommand<>` mediator pattern lives beside the new
  controller-first pattern. Neither replaces the other. The new controllers own their EF logic
  directly because that's what the Gate 5B2A/5B2B tasks required (multiple related tables
  updated in one transaction), and refactoring them into the mediator pattern would be a
  broader change than this gate authorised.

## Bypasses and violations checked

| Concern | Result |
| --- | --- |
| Direct database access from client code | Not present. All client HTTP goes through `Core/Http/I*RestService.cs` interfaces registered under `RegisterHttpLayer.cs`. |
| Client-authoritative validation | Not present. `WillIntakeValidator` is a server-side class. The client mirrors labels/UX but the server always re-validates. |
| Raw SQL added without a clear migration need | Only additive `CREATE TABLE / ADD COLUMN / DROP NOT NULL` statements in two SQL files. No `SELECT` string interpolation into `ExecuteSqlRawAsync`. |
| Duplicate authorization logic | The two new authorization methods (`CanAccessEstateMatterAsync`, `CanAccessChecklistItemAsync`) extend the existing service; no ad-hoc `_currentUserService`-only checks in the new controllers. |
| Hardcoded user IDs | Not present. Actor is always `_currentUserService.AccountId`. |
| Hardcoded localhost values outside recovery configuration | Verified: no `localhost:5xxx` string literals introduced in server or client code by Claude's commits. |
| Business logic embedded entirely in Razor components | Progress and status-transition rules live in DB-free static classes (`ChecklistProgressCalculator`, `ChecklistTransitionValidator`) — unit-testable outside a page. |
| API endpoints returning EF entities directly | Both new controllers wrap EF entities in dedicated response DTOs (`EstateMatterResponse`, `ChecklistItemResponse`, `ChecklistItemHistoryResponse`, `WillIntakeResponse`). |
| Sensitive data added to broad customer list DTOs | The **new** `WillIntakeController.List` and `EstateMatterController.List` project only display fields — verified by inspection. The **inherited** `CustomerDto` still leaks IDNumber/MonthlyIncome/DateOfBirth via the advanced search endpoint; recorded in `07_SECURITY_AND_AUTHORIZATION_AUDIT.md`. |
| New dependencies with no clear benefit | No new NuGet packages added by Claude. |
| Reintroduction of old production URLs or credentials | None found. `.env` remains gitignored; `.env.recovery.example` unchanged; audit-generated safety copies live under `outputs/safety/`. |

## Compatibility fields preserved

The inherited `wishes_id` column on `customer` is retained (not dropped) and made nullable, so
old rows keep their lookup value while new intakes use the structured `customer_wishes` table.
The comment in `Migration_Gate5B2A.sql` documents this compatibility policy explicitly:

> `wishes_id becomes optional: existing customers keep their lookup wish, new intakes use customer_wishes`

The old `Wishes` entity and `WishesId` navigation property remain on `Customer` for the same
reason. No silent conversion is attempted.
