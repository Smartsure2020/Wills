# Account Authorization

Implemented:

- account enumeration requires manage-all;
- account creation requires manage-all;
- account update requires self or manage-all;
- ordinary self-update cannot change `ManageAll`;
- manage-all update can change `ManageAll`;
- final active manage-all account cannot be demoted.

Files:

- `WillApp.Server/Security/IRecordAuthorizationService.cs`
- `WillApp.Server/Security/RecordAuthorizationService.cs`
- `WillApp.Server/Controllers/Accounts/Queries/GetBrokers/GetBrokersController.cs`
- `WillApp.Server/Controllers/Accounts/Commands/Create/CreateAccountController.cs`
- `WillApp.Server/Controllers/Accounts/Commands/Update/UpdateController.cs`
