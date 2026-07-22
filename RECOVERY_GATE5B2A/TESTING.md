# Gate 5B2A -- Testing

## Test File

`RecoveryGate5B2ATests.cs` -- 27+ test cases.

## Coverage Areas

### Schema Tests

- IntakeStatus enum ordinals match expected values (Draft=0, ReadyForReview=1, Submitted=2)
- Entity shapes include all new properties
- WishesId is nullable (int?)

### Migration Tests

- Migration script is additive (no DROP statements)
- Migration is idempotent (safe to run twice)

### Validation Tests

- Mandatory fields enforced at submission
- Burial and Cremation are mutually exclusive
- LivingWill and MemorialPreference are independent (no mutual constraint)
- RegisteredDonor must be explicitly set (not null)
- WillDonate must be explicitly set (not null)
- Conditional executor fields required when ElevateExecutorNominated=false
- Empty spouse shell rejected (spouse present but missing required fields)
- Empty child shell rejected
- MaidenName is optional (does not fail validation when absent)
- Single spouse structural constraint enforced

### Controller Tests

- All 7 endpoints respond correctly
- Authentication required on each endpoint
- Record-level authorization enforced (5+ checks covering Get, Update, Validate, Submit, Reopen)
- Optimistic concurrency returns 409 on RowVersion mismatch
- Workflow transitions follow state machine rules
- Transaction atomicity on multi-entity operations
- No exception details leaked in error responses
- List endpoint excludes sensitive fields
- Validator reuse confirmed (same validator for ValidateForReview and Submit)
- Relation type IDs match lookup catalog

### Regression Tests

- Existing customer creation (AddCustomerCommand) unaffected by schema changes
- CustomerConfig retains all pre-existing lookup relationships
- Wishes entity coexists with nullable WishesId

### Client Structural Tests

- All pages exist: WillIntakeListPage, WillIntakePage, WillIntakeDetailPage
- IWillIntakeRestService registered
- CSS files present and contain expected selectors
