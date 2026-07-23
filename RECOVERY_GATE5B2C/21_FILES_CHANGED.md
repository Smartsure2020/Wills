# 21 — Files Changed

## Modified (16)

| File | Why |
| --- | --- |
| `.gitignore` | Added `RECOVERY_GATE5B2C/_run/` (runtime artifacts pattern, mirrors the existing `RECOVERY_GATE5B2AB_AUDIT/_run/` rule) |
| `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate3ATests.cs` | Updated the EF-model table-count assertion (31 → 36) for the 5 new additive tables — see `17_UNIT_TEST_RESULTS.md` |
| `Will-Server-master/WillApp.Server/DataAccess/Contexts/ApplicationDbContext.cs` | Added 5 new `DbSet<T>` properties |
| `Will-Server-master/WillApp.Server/DataAccess/Contexts/IApplicationDbContext.cs` | Added 5 new `DbSet<T>` interface members |
| `Will-Server-master/WillApp.Server/DataAccess/Entities/Customer.cs` | Added `EstateCalculationSnapshots` navigation collection |
| `Will-Server-master/WillApp.Server/DataAccess/Entities/EstateMatter.cs` | Added `EstateCalculationSnapshots` navigation collection |
| `Will-Server-master/WillApp.Server/DataAccess/Npg/NpgColumn.cs` | Added 5 new nested column-name classes |
| `Will-Server-master/WillApp.Server/DataAccess/Npg/NpgTable.cs` | Added 5 new table-name constants |
| `Will-Server-master/WillApp.Server/DataAccess/Recovery/RecoveryDatabaseBootstrap.cs` | Added `ApplyGate5B2CMigrationAsync` + `SeedEstateCalculatorRulesetV1Async`, wired into `EnsureCreatedAndSeedAsync` |
| `Will-Server-master/WillApp.Server/Security/IRecordAuthorizationService.cs` | Added `CanAccessEstateCalculationSnapshotAsync` |
| `Will-Server-master/WillApp.Server/Security/RecordAuthorizationService.cs` | Implemented the new method |
| `Will-Server-master/WillApp.Server/Shared/Providers/EndpointProvider.cs` | Added `EstateCalculator` nested class (4 action-name consts) |
| `Will-Server-master/WillApp.Server/Shared/Providers/RouteProvider.cs` | Added `EstateCalculator` route constant |
| `willapp-client-master/WillApp.Client/Core/Http/RegisterHttpLayer.cs` | Registered the new Refit client |
| `willapp-client-master/WillApp.Client/Layout/NavMenu.razor` | Added "Fees Calculator" nav link |
| `willapp-client-master/WillApp.Client/wwwroot/css/estate.css` | Added calculator-specific CSS classes, reusing existing `form-card`/`form-grid` conventions |

## New (21, plus the two documentation folders)

| File | Purpose |
| --- | --- |
| `Will-Server-master/WillApp.Server/Calculator/PlanCode.cs` | Plan enum |
| `Will-Server-master/WillApp.Server/Calculator/EstateCalculatorTariffCode.cs` | Tariff key constants |
| `Will-Server-master/WillApp.Server/Calculator/EstateCalculatorRulesetSnapshot.cs` | Ruleset value objects |
| `Will-Server-master/WillApp.Server/Calculator/EstateCalculatorInput.cs` | Request DTO |
| `Will-Server-master/WillApp.Server/Calculator/EstateCalculatorOutput.cs` | Response DTO |
| `Will-Server-master/WillApp.Server/Calculator/EstateCalculatorEngine.cs` | Orchestrator |
| `Will-Server-master/WillApp.Server/Calculator/EstateCalculatorRulesetLoader.cs` | DB → snapshot reconstruction |
| `Will-Server-master/WillApp.Server/Calculator/Excel/ExcelPv.cs` | The one `double` boundary |
| `Will-Server-master/WillApp.Server/Calculator/Excel/ExcelMath.cs` | RoundUp + conveyance band lookup |
| `Will-Server-master/WillApp.Server/Calculator/LineItems/FeeRules.cs` | F16, F30, F50, F63 |
| `Will-Server-master/WillApp.Server/Calculator/LineItems/DisbursementRules.cs` | G6–G63 |
| `Will-Server-master/WillApp.Server/Calculator/LineItems/CashLiabilityRules.cs` | H41–H63 |
| `Will-Server-master/WillApp.Server/Calculator/LineItems/PlanRules.cs` | J4–L4, J5/K5, J6/K6, K7–K13 |
| `Will-Server-master/WillApp.Server/Calculator/LineItems/LifeCoverRules.cs` | J17, J19 |
| `Will-Server-master/WillApp.Server/DataAccess/Entities/EstateCalculatorRuleset.cs` | Ruleset header entity |
| `Will-Server-master/WillApp.Server/DataAccess/Entities/EstateCalculatorRulesetTariff.cs` | Tariff entity |
| `Will-Server-master/WillApp.Server/DataAccess/Entities/EstateCalculatorRulesetPlan.cs` | Plan entity |
| `Will-Server-master/WillApp.Server/DataAccess/Entities/EstateCalculatorRulesetConveyanceBand.cs` | Conveyance band entity |
| `Will-Server-master/WillApp.Server/DataAccess/Entities/EstateCalculationSnapshot.cs` | Snapshot entity |
| `Will-Server-master/WillApp.Server/DataAccess/Enums/EstateCalculatorRulesetApprovalStatus.cs` | Ruleset approval-status enum |
| `Will-Server-master/WillApp.Server/DataAccess/Configs/EstateCalculatorRulesetConfig.cs` | EF configs for ruleset + 3 child entities |
| `Will-Server-master/WillApp.Server/DataAccess/Configs/EstateCalculationSnapshotConfig.cs` | EF config for snapshot |
| `Will-Server-master/WillApp.Server/DataAccess/Recovery/EstateCalculatorRulesetV1Catalog.cs` | Single source of truth for every workbook constant |
| `Will-Server-master/WillApp.Server/DataAccess/Recovery/EstateCalculatorRulesetGuard.cs` | Immutability guard |
| `Will-Server-master/WillApp.Server/DataAccess/Schema/Migration_Gate5B2C.sql` | Additive migration |
| `Will-Server-master/WillApp.Server/Controllers/EstateCalculator/EstateCalculatorController.cs` | API controller |
| `Will-Server-master/WillApp.Server/Controllers/EstateCalculator/EstateCalculatorSaveRequest.cs` | Save request DTO |
| `Will-Server-master/WillApp.Server/Controllers/EstateCalculator/EstateCalculatorSnapshotResponse.cs` | Response DTOs |
| `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate5B2CTests.cs` | 50 behavioural tests |
| `Will-Server-master/WillApp.Server.CalculatorParityCli/` (csproj + `Program.cs`) | Offline parity CLI |
| `willapp-client-master/WillApp.Client/Core/Models/EstateCalculatorModels.cs` | Client DTO mirrors |
| `willapp-client-master/WillApp.Client/Core/Http/IEstateCalculatorRestService.cs` | Refit interface |
| `willapp-client-master/WillApp.Client/Pages/EstateCalculatorPage.razor` (+ `.razor.cs`) | Calculator UI |
| `RECOVERY_GATE5B2C/` | This 24-file documentation set + the (gitignored) parity harness runtime output |
| `RECOVERY_GATE5B2C_HANDOFF/` | The Cowork static-analysis bundle this gate treated as authoritative (kept alongside, per its own § "How the PS session should use this") |

## Explicitly NOT touched

- The management workbook itself (never committed, gitignored, read only via temp-copy Excel COM).
- Will Intake, intake history, Estate Matter authorization, or the 28-step checklist (Gates 5B1A/5B1A.1/5B2A/5B2B/5B2AB/5B2AB.2 surfaces).
- The pre-existing, unrelated `Components/Calculator.razor` (a `CalculationItem`-based legacy feature — different purpose, different data model).
- `.claude/` — confirmed not staged before commit (see `22_COMMANDS_RUN.md`).
