# Root Cause

## Two distinct failures

### 1. FlowType FK violation (prior session)

```
SQLSTATE: 23503
Constraint: FK_flow_control_flow_type_flow_type_id
```

`AddCustomerCommand` inserts `FlowControl` with `FlowTypeId = 1`, but no `flow_type` row existed. Fixed by seeding FlowType ID 1 in `RecoveryDatabaseBootstrap.SeedTechnicalRowsAsync`. The Docker container was never rebuilt after the code change.

### 2. Inverted RelationType validation (this session)

After rebuilding with the FlowType seed, submissions still returned HTTP 500. No exception was logged because the failure occurred in the command's validation path, not the catch block.

`AddCustomerCommand.LookupValuesExistAsync` used:

```csharp
_context.RelationType.AllAsync(type => relationTypeIds.Contains(type.Id), cancellationToken)
```

This checks "are ALL relation types in the DB contained in the submitted list" — the inverse of the intended check. With 4 relation types seeded but only 1 submitted, `AllAsync` returned `false`, the command returned `DomainErrors.InvalidLookup`, and the controller mapped it to HTTP 500.

Fixed by replacing `AllAsync` with a `CountAsync` comparison: count matching DB rows and compare against the count of submitted IDs.

## Why no API logs appeared

The `_logger.LogError` call is inside the command's `catch (Exception)` block. The `AllAsync` validation failure returns `Result.Failure` through the normal code path — no exception is thrown, so the catch block never runs and no log is written.
