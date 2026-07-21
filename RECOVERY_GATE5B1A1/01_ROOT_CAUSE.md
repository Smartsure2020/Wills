# Root Cause

## Error

```
SQLSTATE: 23503
Constraint: FK_flow_control_flow_type_flow_type_id
Table: flow_control
Column: flow_type_id
Referenced table: flow_type
```

## Sequence

1. Client submits `POST /api/Customer/Add` with valid demo lookup IDs.
2. `AddCustomerController.Add` validates Country, MaritalStatus, Wishes — all pass.
3. `AddCustomerCommand.ExecuteAsync` begins a database transaction.
4. Customer row inserted successfully (FK to `country`, `martial_status`, `wishes`, `account` all satisfied).
5. Relation rows inserted successfully (FK to `relation_type`, `account` satisfied).
6. `CustomerRelation` join rows inserted successfully.
7. `FlowControl` insert with `FlowTypeId = 1` fails — no `flow_type` row with `id = 1` exists in the recovery database.
8. Exception caught; transaction rolled back; customer, relation, and customer-relation rows removed.
9. Command returns `Result.Failure(DomainErrors.DbInsert)`.
10. Controller returns HTTP 500 with generic error message and request ID.

## Why FlowType Was Missing

`RecoveryDatabaseBootstrap.SeedTechnicalRowsAsync` was added to seed `FlowType { Id = 1 }` but the Docker container was never rebuilt after the code change. The prior session's Docker daemon stopped responding during container recreation.

## Fix

Rebuild the API container so the bootstrap runs on startup and seeds the required technical rows. The seed is idempotent — safe to run against an existing database.
