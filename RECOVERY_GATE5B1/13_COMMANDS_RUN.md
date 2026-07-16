# Commands Run

All commands were read-only except branch creation and documentation staging/commit. No application functionality was edited.

Repository and inputs:

- `git status --short --branch`
- `git log -1 --format='%H%n%s'`
- `git switch -c recovery/gate-5b1-management-requirements-audit`
- `Get-FileHash -Algorithm SHA256` on the four external inputs
- Read-only workbook extraction with bundled Python `openpyxl`; output was not written to Git
- Read-only inspection of the supplied `Wills_Management_Requirements_Audit.md`

Source audit:

- `rg` searches for customer, relation, wishes, calculator, flow, executor, authorization, validation, migration, seed and route symbols
- Read-only inspection of EF entities/configurations, `ApplicationDbContext`, `Tables.sql`, recovery bootstrap, DTOs, mappings, commands, controllers, queries, client pages/components/contracts/models, and existing recovery/security tests
- Route inventory via controller `[Route]`/`[Http...]` and client `@page` source inspection

Required validation, read-only only:

- Recovery/security tests
- Server build
- Client `RECOVERY_LOCAL` build
- Static EF/schema inspection without database connection
- Route inventory
- Recovery Compose/external-isolation scan without staging deployment

Validation results:

- `dotnet test ...WillApp.Server.RecoveryTests.csproj --no-restore --verbosity minimal`: PASS, 21/21. Existing compiler warnings were emitted during the test build.
- `dotnet build ...WillApp.Server.sln --no-restore --verbosity minimal`: PASS, 0 warnings, 0 errors.
- `dotnet build ...WillApp.Client.sln --no-restore --verbosity minimal /p:DefineConstants=RECOVERY_LOCAL`: PASS, 0 warnings, 0 errors.
- Static schema inspection: `Tables.sql` contains 15 `CREATE TABLE` statements while the EF model has 21 entity files/tables; this confirms the checked-in SQL is not the complete recovery schema source.
- Route inventory: controller and client route attributes were enumerated; management-specific customer edit, calculator rules, and checklist-template endpoints were not found.
- `docker compose --env-file .env.recovery.local -f docker-compose.recovery.yml config --quiet`: PASS.
- `docker network inspect willapp-recovery_recovery-internal --format '{{.Internal}}'`: `true`.
- Production host/AWS/external auth scan across active recovery configuration: no matches. `http://localhost:5999/unavailable-identity-manager` remains only as the intentional disabled local placeholder.
- Workbook copy check: 0 `.xlsx` files under `RECOVERY_GATE5B1`.

The first test/build attempt was run concurrently and hit a shared .NET intermediate-file lock. The same checks were rerun serially and passed; no source change was made for that environment contention.

Explicitly not run:

- Historical PostgreSQL or any historical database connection
- Historical Keycloak or identity-manager connection
- AWS/S3 or production email connection
- Staging deployment, remote server access, DNS, certificates or real data use
- Database rebuild, migration, backfill or seed mutation
- Package upgrades or application behavior changes
