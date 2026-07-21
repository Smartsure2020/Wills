# Test Results

## Read-only and focused validation

| Check | Result |
|---|---|
| Recovery/security test suite | PASS: 26 passed, 0 failed |
| Server build | PASS: .NET 8, 0 warnings, 0 errors |
| Client `RECOVERY_LOCAL` build | PASS: 0 errors; 113 existing warnings |
| Recovery Compose render | PASS |
| Authenticated lookup smoke | PASS: all four lookup routes returned expected demo rows |
| Unauthenticated lookup smoke | PASS: lookup routes returned HTTP 401 |
| Demo seed restart/idempotence | PASS: 1 country, 4 marital, 4 relation and 1 wishes row |
| External-isolation scan | PASS: recovery configuration and observed requests remained local-only |
| Docker health | PASS after final frontend rebuild/recreate: all six recovery services healthy |

The focused tests cover catalog distinctness, recovery-only enablement, bootstrap idempotence markers, server lookup validation, customer form state/UX markers, CSP/menu assets and external-endpoint restrictions.

The final visible-browser harness was run in a separate local Edge profile. It reached the local application shell, but the session did not complete the Blazor authenticated form before the bounded harness timeout. This is recorded as a verification limitation, not as a claim of browser acceptance.
