# Gate 5B1A.1 — Customer Submit Repair

**Status**: Code repair complete. Pending Docker rebuild and human browser acceptance.

## Problem

`POST /api/Customer/Add` returned HTTP 500 Internal Server Error. The customer form submitted successfully to the API, but the server-side transaction failed and rolled back.

## Root Cause

PostgreSQL foreign-key violation: `FK_flow_control_flow_type_flow_type_id`. The `AddCustomerCommand` creates a `FlowControl` record with `FlowTypeId = 1`, but the recovery database had no `flow_type` row with ID 1. SQLSTATE `23503`.

The transaction correctly rolled back, removing the partially-inserted customer and relation rows. However, the controller returned an opaque HTTP 500 with no actionable detail for the browser.

## Fix

1. **Bootstrap seed** (already coded in prior session): `RecoveryDatabaseBootstrap.SeedTechnicalRowsAsync` idempotently inserts `FlowType { Id = 1, Description = "Recovery customer setup" }` before any customer creation can occur.

2. **Controller relation-type validation**: `AddCustomerController` now validates family-member `RelationTypeId` values against the database before calling the command, returning HTTP 400 for invalid lookup IDs instead of letting them cascade to a 500.

3. **Client error handling**: `CustomerAddPage` now distinguishes 400 (validation) from 500 (server error), displays a visible error banner with `role="alert"`, retains entered values on failure, shows a success toast before navigating, and prevents double-click submission.

## Scope

This gate repairs only the customer-create transaction. No Gate 5B2 business expansion (wishes redesign, executor checklist, calculator, staging) was implemented.
