# Gate 3 Readiness

Gate 3 is not ready for production-equivalent reconstruction.

## Ready

- Disposable Docker-based local infrastructure exists.
- Frontend, API, Keycloak, PostgreSQL, and Mailpit can be started locally.
- Local smoke tests pass.
- App database and Keycloak database are isolated.
- App database host port is not exposed.
- No old production hostname appears in runtime logs.

## Not Ready

- No verified application schema.
- No approved seed/lookup data.
- No Keycloak application realm.
- No identity-manager source or approved replacement.
- No production secrets or GitHub workflow variables should be added yet.

## Gate 3 Entry Requirement

Gate 3 should begin only after explicit approval to restore or reconstruct database and Keycloak configuration.
