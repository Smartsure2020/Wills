# Configuration And Dummy Secrets

## Files

- `.env.recovery.example`: committed dummy local-only example values.
- `.env.recovery.local`: intentionally ignored by `.gitignore`.

`git check-ignore -v .env.recovery.local` confirmed the local runtime file is ignored by `.gitignore`.

## Local Values

All configured passwords and users are dummy local values:

- `willapp_recovery`
- `willapp_recovery_password`
- `keycloak_recovery`
- `keycloak_recovery_password`
- `recovery-admin`
- `recovery-admin-password`

## Production Service Avoidance

- API SMTP points to `mailpit`.
- API AWS access key and secret are empty.
- Frontend recovery build points OIDC to local Keycloak.
- Frontend recovery build points identity-manager to an unavailable local placeholder.
- Application DB connection points to `postgres-app`.
- No workflow variables or GitHub secrets were created.
