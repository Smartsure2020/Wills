# Gate 3 Recommendation

Recommended route:

`C. LOCAL KEYCLOAK IMPORT POSSIBLE, BUT USER MIGRATION STILL REQUIRED`

Reason:

- The Keycloak realm export is present, readable, and reports Keycloak version `24.0.5`.
- The export contains the expected `elevate-protector` realm.
- The export contains the expected `elevate-web` and `broker` clients.
- The export contains no users.
- Importing the realm alone will not recreate existing logins.
- Application account mapping depends on Keycloak user IDs, so arbitrary replacement users would be unsafe.

Why not A yet:

`A. LEGACY IMAGE + DATABASE + HISTORICAL KEYCLOAK VALIDATION READY` is not confirmed because the historical database identity check and backup validation are still pending.

Why not B yet:

`B. RECOVERED SOURCE + DATABASE + HISTORICAL KEYCLOAK VALIDATION READY` is not confirmed because the historical database identity check and backup validation are still pending.

Why not D:

`D. DATABASE OR IMAGE RECOVERY BLOCKED` is too strong for the whole recovery. Docker image recovery succeeded and the realm export is valid. The database work is blocked only by local tooling/interactive credential handling in this session, not by evidence that the database is unrecoverable.

Future maintainability:

Prefer recovered source builds for the future maintainable application unless further comparison proves the historical images contain material code missing from source.

Historical image role:

Use historical images as comparison evidence and, if needed, temporary compatibility tests. Do not treat them as the final production release by default.

Stop point:

Stop before Gate 3 and wait for approval.
