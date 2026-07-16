# Files Reviewed

## Requirements inputs outside Git

- `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\management-requirements\Database - Required Fields & Flow.xlsx`
- `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\management-requirements\Estate Fees Calculator - Presenting Tool.xlsx`
- `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\management-requirements\Executor Checklist - To wind up an Estate.xlsx`
- `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\management-requirements\Wills_Management_Requirements_Audit.md`

## Server persistence and API

- `Will-Server-master/WillApp.Server/DataAccess/Entities/Customer.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/Relation.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/CustomerRelation.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/Wishes.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/Country.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/MaritalStatus.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/RelationType.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/CalculationItem.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/CalculationItemType.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/FlowControl.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/FlowControlItem.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Entities/FlowItem.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/CustomerConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/RelationConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/CustomerRelationConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/CalculationItemConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/FlowControlConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/FlowControlItemConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Configs/FlowItemConfig.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Contexts/ApplicationDbContext.cs`
- `Will-Server-master/WillApp.Server/DataAccess/Schema/Tables.sql`
- `Will-Server-master/WillApp.Server/DataAccess/Recovery/RecoveryDatabaseBootstrap.cs`
- Customer add/get controllers, commands, DTOs, mappings and lookup controllers
- Calculator item controllers, mappings and DTOs
- Flow create/update/get controllers, commands, queries, mappings and request DTOs
- `Will-Server-master/WillApp.Server/Security/RecordAuthorizationService.cs`

## Client UI and contracts

- `willapp-client-master/WillApp.Client/Pages/CustomerAddPage.razor(.cs)`
- `willapp-client-master/WillApp.Client/Pages/CustomerProfilePage.razor(.cs)`
- `willapp-client-master/WillApp.Client/Pages/CalculatorPage.razor(.cs)`
- `willapp-client-master/WillApp.Client/Components/Calculator.razor(.cs)`
- `willapp-client-master/WillApp.Client/Pages/ExecutorFlow.razor(.cs)`
- `willapp-client-master/WillApp.Client/Components/ExecutorFlowItem.razor(.cs)`
- `willapp-client-master/WillApp.Client/Components/ExecutorCardItem.razor(.cs)`
- Customer, relation, calculation, flow request/response contracts, models and REST interfaces

## Tests and configuration

- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate3ATests.cs`
- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate4ASecurityTests.cs`
- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate4BSecurityTests.cs`
- `docker-compose.recovery.yml`, `docker-compose.staging.yml`, `.env.staging.example`
- Gate 4A, Gate 4B and Gate 5A documentation relevant to security and staging boundaries
