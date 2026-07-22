# Gate 5B2B -- Files Changed

## New files

### Server -- data model
- `Will-Server-master/WillApp.Server/DataAccess/Entities/EstateMatter.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/ChecklistTemplate.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/ChecklistTemplateItem.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/ChecklistInstance.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/ChecklistInstanceItem.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/ChecklistItemHistory.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/ChecklistItemDocument.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Enums/EstateMatterStatus.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Enums/ChecklistItemStatus.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Enums/ChecklistLegalReviewStatus.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Enums/ChecklistTemplateApprovalStatus.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/EstateMatterConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/ChecklistTemplateConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/ChecklistTemplateItemConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/ChecklistInstanceConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/ChecklistInstanceItemConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/ChecklistItemHistoryConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/ChecklistItemDocumentConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Recovery/ExecutorChecklistTemplateV1Catalog.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Schema/Migration_Gate5B2B.sql`
- `Will-Server-master/WillApp.Server/DataAccess/Dtos/EstateMatterResponse.cs`

### Server -- controller / pure logic
- `Will-Server-master/WillApp.Server/Controllers/EstateMatters/EstateMatterController.cs`
- `Will-Server-master/WillApp.Server/Controllers/EstateMatters/EstateMatterCreateRequest.cs`
- `Will-Server-master/WillApp.Server/Controllers/EstateMatters/ChecklistTransitionValidator.cs`
- `Will-Server-master/WillApp.Server/Controllers/EstateMatters/ChecklistProgressCalculator.cs`

### Tests
- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate5B2BTests.cs`

### Client
- `willapp-client-master/WillApp.Client/Core/Models/EstateMatterModels.cs`
- `willapp-client-master/WillApp.Client/Core/Http/IEstateMatterRestService.cs`
- `willapp-client-master/WillApp.Client/Pages/EstateMatterListPage.razor` (+ `.razor.cs`)
- `willapp-client-master/WillApp.Client/Pages/EstateMatterDetailPage.razor` (+ `.razor.cs`)
- `willapp-client-master/WillApp.Client/wwwroot/css/estate.css`

### Documentation
- `RECOVERY_GATE5B2B/00_GATE5B2B_SUMMARY.md` through `12_REMAINING_LIMITATIONS.md` (this set)

## Modified files

- `Will-Server-master/WillApp.Server/DataAccess/Contexts/ApplicationDbContext.cs` -- 7 new `DbSet<T>`.
- `Will-Server-master/WillApp.Server/DataAccess/Contexts/IApplicationDbContext.cs` -- 7 new `DbSet<T>`.
- `Will-Server-master/WillApp.Server/DataAccess/Entities/Customer.cs` -- added `EstateMatters` collection.
- `Will-Server-master/WillApp.Server/DataAccess/Entities/Document.cs` -- added `ChecklistItemDocuments` collection.
- `Will-Server-master/WillApp.Server/DataAccess/Npg/NpgTable.cs` -- 7 new table-name constants.
- `Will-Server-master/WillApp.Server/DataAccess/Npg/NpgColumn.cs` -- new nested classes for the new tables' columns.
- `Will-Server-master/WillApp.Server/DataAccess/Recovery/RecoveryDatabaseBootstrap.cs` -- wires `ApplyGate5B2BMigrationAsync` + `SeedChecklistTemplateV1Async` into the boot sequence.
- `Will-Server-master/WillApp.Server/Security/IRecordAuthorizationService.cs` / `RecordAuthorizationService.cs` -- added `CanAccessEstateMatterAsync` / `CanAccessChecklistItemAsync`.
- `Will-Server-master/WillApp.Server/Shared/Providers/RouteProvider.cs` / `EndpointProvider.cs` -- added the `EstateMatter` route + endpoint names.
- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate3ATests.cs` -- bumped the hard-coded EF table-count assertion from 23 to 30 to account for the 7 new tables (see `08_TEST_RESULTS.md`).
- `willapp-client-master/WillApp.Client/Core/Http/RegisterHttpLayer.cs` -- registers `IEstateMatterRestService`.
- `willapp-client-master/WillApp.Client/Core/Services/INavigatorService.cs` / `NavigatorService.cs` -- added Estate Matter navigation methods.
- `willapp-client-master/WillApp.Client/Layout/NavMenu.razor` -- added "Estate Matters" link.
- `willapp-client-master/WillApp.Client/wwwroot/index.html` -- links `estate.css`.

No file belonging to the Gate 5B2A will-intake feature, Gate 4A/4B authorization, or the generic
Flow/FlowControl/FlowItem pipeline was modified.

## Follow-up fix -- CustomerProfilePage routing gap

### Modified

- `willapp-client-master/WillApp.Client/Pages/CustomerProfilePage.razor` -- removed the old
  "Start Executor Flow" `AddButton` (previously line 488) and its now-empty wrapping `else`
  branch; added a new section listing the customer's existing Estate Matters (if any) and a
  "Create Estate Matter" button gated on `Customer.IntakeStatus == IntakeStatus.Submitted`. Added
  `@using WillApp.Client.Core.Models` for the `IntakeStatus` enum reference. The old "Assign
  Flow" modal and `StartExecutorFlow` button inside it are untouched (now simply unreachable,
  since nothing opens `_assignModalState` anymore).
- `willapp-client-master/WillApp.Client/Pages/CustomerProfilePage.razor.cs` -- injected
  `IEstateMatterRestService`; added `EstateMatters` list, `LoadEstateMattersAsync()` (called from
  `OnInitializedAsync`, filters `IEstateMatterRestService.List()` by `CustomerId`), and
  `CreateEstateMatter(bool confirmDuplicate)` (posts to `EstateMatterCreateRequest`, navigates to
  `_navigator.GoToEstateMatterDetail(response.Content)` on success, surfaces a duplicate-matter
  conflict / generic error otherwise). `OnExecutorFlowClick`/`StartExecutorFlow` and the
  `IFlowRestService.CreateControl` call are unchanged.
- `Will-Server-master/WillApp.Server/DataAccess/Dtos/Responses/CustomerDto.cs` -- additive
  `IntakeStatus` field so `GetCustomerController`'s response can drive the new button's
  visibility.
- `Will-Server-master/WillApp.Server/DataAccess/Mappings/CustomerEntityMappings.cs` -- maps the
  new field in `MapToDetailedCustomerDto`.
- `willapp-client-master/WillApp.Client/Core/Models/CustomerDto.cs` -- matching additive
  `IntakeStatus` field on the client DTO.
- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate5B2BTests.cs` -- 5 new tests (see
  `08_TEST_RESULTS.md`).

Not touched by this fix: `EstateMatterController.cs`, the Gate 5B2B data model/migration, the
Flow/FlowControl/FlowItem entities, `CreateFlowControlController.cs`, or the
`/api/Flow/CreateControl` endpoint.
