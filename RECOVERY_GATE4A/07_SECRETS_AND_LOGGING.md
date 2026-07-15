# Secrets And Logging

Secret review:

- `.gitignore` ignores `.env` and `.env.*`.
- `.env.recovery.example` remains committed as a non-secret example.
- `.env.recovery.local` remains ignored.
- Recovery Compose uses environment substitution for database and Keycloak values.
- AWS and SMTP secret fields are blank in recovery Compose.
- Frontend compiled assets are checked by tests for historical endpoint isolation.
- No passwords, access tokens, cookies, database dumps, realm exports, Docker archives, customer data, or private keys were added.

Not printed:

- Runtime passwords.
- Access tokens.
- Cookies.
- Private keys.

Logging and exception handling:

- Global unhandled API exceptions now log the exception with a request ID.
- Client error response is generic and includes the request id as the ProblemDetails instance.
- The handler does not serialize `exception.Message` to clients.
- Existing local catch blocks remain in server/client code; several swallow exceptions and should be cleaned up in a separate focused pass.

Known sensitive data shape:

- Document password metadata exists in legacy document DTOs and UI.
- Gate 4A did not redesign document password handling.
- Staging should decide whether document password fields are still required and whether they need encryption/masking.
