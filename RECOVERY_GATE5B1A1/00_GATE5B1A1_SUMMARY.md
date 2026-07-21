# Gate 5B1A.1 — Customer Submit Repair

**Status**: CLOSED — 2026-07-21. All fixes verified, tests passing, human browser + API smoke test accepted.

## Problem

`POST /api/Customer/Add` returned HTTP 500 Internal Server Error. The customer form submitted successfully to the API, but the server-side transaction failed and rolled back.

## Root Causes (dual)

**1. FlowType FK violation (prior session, deployed this session)**
PostgreSQL foreign-key violation `FK_flow_control_flow_type_flow_type_id`. `AddCustomerCommand` inserts `FlowControl` with `FlowTypeId = 1`, but no `flow_type` row existed. Fixed by seeding FlowType ID 1 in `RecoveryDatabaseBootstrap.SeedTechnicalRowsAsync`. Docker container was never rebuilt after the prior session's code change.

**2. Inverted RelationType validation (diagnosed and fixed this session)**
After rebuilding with the FlowType seed, HTTP 500 persisted. `LookupValuesExistAsync` used `AllAsync(type => relationTypeIds.Contains(type.Id))` which checks "are ALL DB rows in the submitted list" — the inverse of intended. With 4 relation types seeded but only 1 submitted, returned false, causing `DomainErrors.InvalidLookup` → HTTP 500. No logs appeared because the failure returned through the normal code path (no exception thrown). Fixed by replacing `AllAsync` with `CountAsync` + count comparison.

## Fix

1. **Bootstrap seed** (already coded in prior session): `RecoveryDatabaseBootstrap.SeedTechnicalRowsAsync` idempotently inserts `FlowType { Id = 1, Description = "Recovery customer setup" }` before any customer creation can occur.

2. **Controller relation-type validation**: `AddCustomerController` now validates family-member `RelationTypeId` values against the database before calling the command, returning HTTP 400 for invalid lookup IDs instead of letting them cascade to a 500.

3. **Client error handling**: `CustomerAddPage` now distinguishes 400 (validation) from 500 (server error), displays a visible error banner with `role="alert"`, retains entered values on failure, shows a success toast before navigating, and prevents double-click submission.

## Scope

This gate repairs only the customer-create transaction. No Gate 5B2 business expansion (wishes redesign, executor checklist, calculator, staging) was implemented.
