# Transaction Fix

## Bootstrap Seed (pre-existing)

`RecoveryDatabaseBootstrap.SeedTechnicalRowsAsync` idempotently seeds:

- `FlowType { Id = 1, Description = "Recovery customer setup" }` — required by `AddCustomerCommand` when creating the customer's flow-control record.
- `AccountType { Id = 2, Description = "Administrator" }` — required for the recovery admin account.
- Admin `Account` row — if `WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID` is configured, seeds a matching account for the authenticated user's Keycloak `sub` claim.

All seeds use existence checks before insert. `SaveChangesAsync` is called once at the end of the seed method.

## Controller Validation (new)

`AddCustomerController.Add` now validates `RelationTypeId` values from the family-member list against the `relation_type` table before calling the command. Invalid IDs return HTTP 400 with a safe message. This closes the gap where the prior controller only validated Country, MaritalStatus, and Wishes lookups.

## Transaction Integrity

The `AddCustomerCommand` transaction covers:

1. Customer insert
2. Relation inserts (for each family member with a name)
3. First `SaveChangesAsync` — generates customer and relation IDs
4. CustomerRelation join inserts
5. Second `SaveChangesAsync`
6. FlowControl insert (with FlowTypeId = 1)
7. Third `SaveChangesAsync`
8. FlowItem inserts (from FlowControlItem templates)
9. Document inserts (from DocumentTemplate records)
10. Final `SaveChangesAsync`
11. `CommitAsync`

On any exception: `RollbackAsync` executes, the error is logged with the account ID, and `DomainErrors.DbInsert` is returned (no exception details exposed).

## Error Response Behavior

| Condition | HTTP Status | Body |
|-----------|-------------|------|
| Invalid country/marital/wishes ID | 400 | Safe message |
| Invalid relation type ID | 400 | Safe message |
| Successful creation | 200 | Customer ID (int) |
| Database/transaction failure | 500 | Safe message + request ID |
