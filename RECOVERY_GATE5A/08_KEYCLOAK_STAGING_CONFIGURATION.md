# Fresh Keycloak Staging Configuration

Create a new realm named `wills-staging` in a fresh Keycloak instance and fresh Keycloak PostgreSQL database. Do not import historical users, tokens, clients, credentials, or production realm state.

Issuer: `https://auth-wills-staging.<approved-company-domain>/realms/wills-staging` (UNRESOLVED until the domain is approved).

Create only the staging web client `wills-web-staging` with exact redirect URI `https://wills-staging.<approved-company-domain>/authentication/login-callback`, exact post-logout URI `https://wills-staging.<approved-company-domain>/`, and exact web origin `https://wills-staging.<approved-company-domain>`. No wildcards. Registration is disabled. Brute-force detection, short idle/max sessions, secure cookies, and MFA for administrators must be reviewed and recorded.

`staging/keycloak-realm.template.json` is a secret-free starting template. Replace only approved domain placeholders during the controlled deployment procedure; do not import it into a historical realm.

The bootstrap administrator credential is supplied externally. The application administrator is a separate account. Keycloak admin access is VPN/IP restricted and never published directly.
