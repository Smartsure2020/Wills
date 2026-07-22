# Gate 5B2A -- Security

## Authentication

- JWT Bearer tokens issued by Keycloak
- All 7 will-intake endpoints decorated with `[Authorize]`
- Token validation configured via Gate 4A/4B infrastructure (unchanged)

## Record-Level Authorization

- `IRecordAuthorizationService.CanAccessCustomerAsync` called on every single-record operation (Get, Update, Validate, Submit, Reopen)
- Returns 403 Forbidden if the authenticated user does not own or is not assigned to the record

## List Endpoint Scoping

- List results are scoped by `AssignedTo` or `CreatedBy` matching the current user
- Users with `CanManageAll` permission see all records
- No cross-tenant data leakage

## Data Protection

- ID numbers masked on client-side review display
- Sensitive fields (IDNumber) excluded from List response payloads
- No real PII in seed data or demo fixtures -- synthetic data only

## Error Handling

- No exception details leaked to clients
- Internal errors return `HttpContext.TraceIdentifier` for correlation
- Structured validation errors returned as 400 without exposing internals

## Unchanged from Gate 4A/4B

- Keycloak realm configuration
- Token endpoint and refresh flow
- Role-based access control infrastructure
