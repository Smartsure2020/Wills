# Identity Provisioning Design

Status: design only. Historical identity-manager remains disabled.

Approved replacement shape for later implementation:

- Server-side Keycloak Admin API adapter in the API project.
- Confidential service client stored only in server-side secret configuration.
- Least-privilege realm-management roles, limited to user create, disable, reset, and role/group assignment.
- One-time password or invitation flow.
- No universal default password.
- No admin credentials in Blazor WebAssembly.
- Audit records for create, disable, reset, and role assignment.
- Manage-all authorization required for administrative user operations.

Proposed flow:

1. Admin creates an account in the API.
2. API validates manage-all authorization.
3. API creates or invites the Keycloak user through the confidential adapter.
4. API stores the application account with the Keycloak subject id.
5. API sends invitation/reset mail through the server mail service when production email is later approved.
6. API records an audit event with actor, target, action, timestamp, and request id.

Explicit non-goals for Gate 4A:

- No restoration of the historical identity-manager image.
- No use of historical identity-manager endpoints.
- No production SMTP.
- No default password.
- No credentials in client-side code.
