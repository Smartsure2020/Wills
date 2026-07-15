# Files Changed

Security/authentication:

- `Will-Server-master/WillApp.Server/Program.cs`
- `Will-Server-master/WillApp.Server/Security/IRecordAuthorizationService.cs`
- `Will-Server-master/WillApp.Server/Security/RecordAuthorizationService.cs`
- `Will-Server-master/WillApp.Server/Shared/RegisterLayer.cs`
- Removed `Will-Server-master/WillApp.Server/Core/Configs/RSASecurityKey.cs`
- Removed `Will-Server-master/WillApp.Server/Security/RsaSecurityBuilder.cs`

Record authorization controller guards:

- `Customers/Queries/CustomerController/GetCustomerController.cs`
- `Customers/Queries/CustomerDocumentsController/CustomerDocumentsController.cs`
- `Customers/Queries/CalculationItems/CalculationItemsController.cs`
- `Customers/Commands/UpdateCalculations/UpdateCalculationsController.cs`
- `Customers/Commands/Assign/AssignController.cs`
- `Documents/Queries/DownloadDocument/DownloadController.cs`
- `Documents/Commands/UploadDocument/UploadDocumentController.cs`
- `Documents/Commands/Delete/DeleteDocumentController.cs`
- `Documents/Commands/MoveDocument/MoveDocumentController.cs`
- `Flows/Queries/GetCustomerFlow/GetCustomerFlowController.cs`
- `Flows/Queries/GetOneFlow/GetOneFlowController.cs`
- `Flows/Commands/CreateFlow/CreateFlowController.cs`
- `Flows/Commands/CreateFlowControl/CreateFlowControlController.cs`
- `Flows/Commands/UpdateFlow/UpdateFlowController.cs`
- `Flows/Commands/UpdateFlowStage/UpdateFlowStageController.cs`

Logging, containers, frontend headers:

- `Will-Server-master/WillApp.Server/Shared/Handlers/GlobalExceptionHandler.cs`
- `docker-compose.recovery.yml`
- `willapp-client-master/docker/nginx.conf`

Tests:

- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate4ASecurityTests.cs`

Documentation:

- `RECOVERY_GATE4A/*`
