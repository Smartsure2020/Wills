# Keycloak Export Review

External file:

`C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\keycloak\elevate-protector-realm-export.json`

File evidence:

- Size: `70077` bytes.
- SHA-256: `48D3F17E76642A714C047D7FDA942428DBDB84D019929C3907A8F678B13D443D`.

Static export summary:

- Realm: `elevate-protector`.
- Keycloak version: `24.0.5`.
- Clients: `account`, `account-console`, `admin-cli`, `broker`, `elevate-web`, `realm-management`, `security-admin-console`.
- Group: `ADMIN`.
- Realm roles include: `uma_authorization`, `default-roles-elevate-protector`, `offline_access`.
- Required actions include standard Keycloak actions such as password update, profile update, email verification, TOTP configuration, WebAuthn registration, and delete-account flows.
- Authentication flows include custom/renamed flows including `First broker login - Conditional OTP`, plus standard browser, direct grant, reset credential, registration, clients, docker auth, and SAML ECP flows.
- Protocol mapper names observed include `audience resolve` and `locale`.
- SMTP settings are included.
- Users are not included.
- No client with a populated `secret` field was reported by the static summary.

Client observations:

| Client | Public client | Bearer only | Direct access grants | Standard flow | Implicit flow |
| --- | --- | --- | --- | --- | --- |
| `elevate-web` | true | false | true | true | true |
| `broker` | false | true | false | true | false |

Redirect and web-origin posture:

- `elevate-web` redirect URIs: `*`.
- `elevate-web` web origins: `*`.
- This wildcard posture appears to allow localhost callback URLs for temporary validation through the historical Keycloak realm.
- The wildcard posture is permissive and should be tightened before any production re-release.

Import readiness:

- The export version is Keycloak `24.0.5`, matching the intended compatible local Keycloak environment.
- Static structure is consistent with a realm export that can be imported into a Keycloak 24.0.5-compatible environment.
- The realm was not imported during Gate 2.5.

Login recovery caveat:

The export does not include users. Importing this file alone will not recreate existing logins or preserve existing user IDs. Existing application account mappings depend on Keycloak user IDs, so arbitrary replacement users would break account mapping.
