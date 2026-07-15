# Login Recovery Options

## Route 1: Temporary Validation Through Historical Keycloak

Assessment:

Likely viable for the first existing-user login validation, provided the frontend and API are configured to use the existing historical Keycloak realm and a locally restored application database.

Evidence:

- Realm export confirms realm `elevate-protector`.
- Client `elevate-web` exists.
- Client `broker` exists as a bearer/API client.
- `elevate-web` has wildcard redirect URIs and wildcard web origins.
- Wildcards appear to allow localhost callback URLs for temporary validation.
- Realm export has no users, so the exported realm alone cannot validate existing users.

Required guardrails:

- Do not modify the historical Keycloak configuration.
- Do not reset or delete historical users.
- Do not connect the local API directly to the historical application database.
- Use a local database restore for validation once the backup is created.
- Tighten wildcard redirect URIs and web origins before any production release.

## Route 2: Full Self-hosted Identity Migration

Assessment:

Required for a durable self-hosted recovery because the realm export has no users.

Key requirement:

Keycloak user IDs must continue matching internal account records in PostgreSQL. Replacement users with arbitrary new IDs should not be created because the API account mapping uses Keycloak user IDs.

Needed migration evidence:

- Export existing user metadata and IDs from historical Keycloak.
- Preserve user IDs when importing or recreating users in a self-hosted Keycloak.
- Avoid handling password hashes during this gate.
- Plan a controlled password reset or first-login flow after IDs and account mappings are preserved.

Gate 2.5 conclusion:

Temporary login through historical Keycloak appears viable for validation because of wildcard redirect/web-origin settings, but full identity migration is still required for permanent self-hosting.
