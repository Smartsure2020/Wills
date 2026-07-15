# Disabled External Services

Gate 3A intentionally avoids production and third-party side effects.

Implemented recovery guards:

- API recovery auth uses local Keycloak metadata and JWKS.
- API recovery storage uses `RecoveryStorageService`, not AWS S3.
- Client recovery identity creation returns unavailable instead of calling identity-manager.
- Account mail templates no longer include the historical default password text.
- Mail is routed to local Mailpit.

Leak scan:

- Runtime container logs: 0 matches for production/external service patterns.
- Compiled frontend assets: 0 matches for production/external service patterns.

Known non-runtime references:

- Old `RECOVERY_AUDIT` markdown files still mention historical findings such as the old default password.
- Recovery tests include assertion text that checks the default password is absent from active recovery files.

