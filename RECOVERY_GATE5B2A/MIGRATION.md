# Gate 5B2A -- Migration

## Approach

A single additive SQL script `Migration_Gate5B2A.sql` handles all schema changes.

## Design Principles

- **Additive only** -- uses `ADD COLUMN IF NOT EXISTS` and `CREATE TABLE IF NOT EXISTS`
- **No DROP statements** -- nothing is removed or renamed
- **Idempotent** -- safe to run multiple times; re-execution is a no-op
- **Non-destructive** -- all existing data and columns are preserved

## Execution

The migration is applied by `RecoveryDatabaseBootstrap` in the following order:

1. `EnsureCreatedAsync()` -- ensures base schema exists
2. `Migration_Gate5B2A.sql` -- applies additive changes
3. Seeding -- lookup data and demo fixtures

## Build Integration

The `.csproj` file copies `.sql` files to the build output directory:

```xml
<Content Include="**\*.sql">
  <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
</Content>
```

This ensures the migration script is available at runtime regardless of deployment layout.

## Tables Created

- `NextOfKin` (1:1 with Customer)
- `CustomerWishes` (1:1 with Customer)

## Columns Added

- Customer: Initial, MaidenName, Language, IntakeStatus, SubmittedAt, SubmittedBy, UpdatedAt, RowVersion, executor fields
- Relation: Initial, MaidenName, DateOfBirth, IDNumber
