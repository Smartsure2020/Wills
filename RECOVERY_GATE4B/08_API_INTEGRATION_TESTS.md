# API Integration Tests

Gate 4B added focused recovery/security assertions in:

- `WillApp.Server.RecoveryTests/RecoveryGate4BSecurityTests.cs`

Covered:

- account route guards;
- customer search scoping;
- template write guards;
- flow-item-document chain validation;
- dependency patch floors;
- .NET 8 framework target.

Result:

- `dotnet test WillApp.Server.RecoveryTests.csproj --no-restore --verbosity minimal`
- Passed 21/21.

Limitation:

- A full disposable HTTP integration-test project with multi-user seeded state was not completed in this gate.
