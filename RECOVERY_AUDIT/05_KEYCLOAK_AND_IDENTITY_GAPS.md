# Keycloak And Identity Gaps

## Confirmed Identity Flow

1. Browser loads Blazor WASM.
2. Blazor configures OIDC authorization-code flow with `ResponseType = "code"`.
3. Authority is hardcoded to the old Keycloak realm.
4. Client ID is `elevate-web`.
5. Client sends bearer token to API through `OIDCTokenHandler`.
6. API validates JWT issuer and signature using a hardcoded RSA public key.
7. API current user ID is read from the nameidentifier claim.
8. New users are created by Blazor calling a separate identity-manager service.
9. Internal account rows are created in the API after identity-manager returns a Keycloak user ID.

## Critical Findings

- Universal default password `Password@123` is sent from client-side code during user creation.
- Administrative identity provisioning is performed through a separate external service whose source is missing.
- API does not use Keycloak OIDC discovery or JWKS rotation.
- API disables audience validation.
- Role/group/policy enforcement is not visible in controllers; endpoints generally rely only on `[Authorize]`.
- No realm export was found.

## Required Keycloak Information To Obtain

- Realm export for `elevate-protector`.
- Browser client configuration for `elevate-web`.
- Redirect and logout URI list.
- Whether the frontend client is public or confidential.
- API audience/client configuration.
- Realm roles, client roles, groups, and protocol mappers.
- Required claims for account ID, roles, customer ID, broker assignment, and admin/manage-all behavior.
- Signing key rotation status and JWKS URL.
- SMTP/email settings in Keycloak, if password setup/reset is expected there.
- Identity-manager source, deployment config, API contract, and credentials model.

## Recommendation

Do not recover the existing client-side user provisioning path. Replace it, after approval, with a server-side Keycloak Admin API adapter controlled by the company, and use invite/password-setup or one-time credentials. This is a repair task, not part of this audit.

