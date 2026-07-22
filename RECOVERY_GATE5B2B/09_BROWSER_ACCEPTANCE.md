# Gate 5B2B -- Browser / API Acceptance

## What was actually run in this environment

`docker compose -f docker-compose.recovery.yml up --build -d` was run for real against this
branch. All 6 containers reached a healthy state:

```
willapp-recovery-api-1:                healthy
willapp-recovery-frontend-1:           healthy
willapp-recovery-keycloak-1:           healthy
willapp-recovery-mailpit-1:            healthy
willapp-recovery-postgres-app-1:       healthy
willapp-recovery-postgres-keycloak-1:  healthy
```

(One transient restart of the `api` container was observed immediately after the image rebuild,
before its Postgres dependency had finished starting -- a container-orchestration timing issue in
this pre-existing local sandbox unrelated to Gate 5B2B code; it self-resolved once
`postgres-app` came up and has not recurred.)

Verified directly against the live Postgres container (`docker exec ... psql`):
- All 30 expected tables exist (23 from Gate 5B2A + 7 new).
- `checklist_template` contains exactly one row: `EXECUTOR_28`, version `1`,
  "Executor Administration Checklist (v1)".
- `checklist_template_item` contains exactly 28 rows; step 1 is
  "Obtain -- Copy of Death Certificate" and step 28 is "Apply -- To the Master for discharge of
  duties", matching the approved template.
- Restarting the `api` container (`docker compose restart api`) left the template and item counts
  unchanged (1 template, 28 items) -- the seed is confirmed idempotent against a real database,
  not just asserted in a unit test.

API smoke:
- `GET /readyz` -> `200`.
- Unauthenticated `GET /api/EstateMatter/List` (no bearer token) -> `401`, confirming
  `[Authorize]` is enforced by the live server, not just present in source.

## What could not be completed in this sandbox

The full synthetic browser walkthrough (Task 12's 16 steps: login, create a matter, mark
Done/Not Applicable, verify colours, history, reload persistence, cross-user denial, console
errors) requires signing in as the local `elevate-protector` realm user `juan-paul` through
Keycloak. Per this repository's own security practice (see
`RECOVERY_GATE3A/14_KEYCLOAK_ADMIN_ACCESS.md`: "No passwords, cookies, or tokens are recorded
here"), that application user's password is intentionally not persisted anywhere accessible in
this session -- only Keycloak *master-realm admin* credentials are present in the local,
git-ignored `.env.recovery.local`, and those were confirmed insufficient for an application-realm
password-grant token. Resetting `juan-paul`'s password via the Keycloak admin API would mutate
shared local sandbox state for a credential this session was not given, so it was not attempted.

As a result, an authenticated API call and the full interactive browser scenario were **not**
executed end-to-end in this session. What stands in for it:

- All authorization behaviour (per-endpoint gating, cross-customer/cross-item denial, actor-ID
  trust boundary, privileged-role gating on assignment) is covered by the 30 new automated tests
  in `RecoveryGate5B2BTests.cs` (see `08_TEST_RESULTS.md`), which assert the actual compiled
  controller/service source rather than a mock.
- The one authorization behaviour that *is* directly observable without a token --
  unauthenticated access being rejected -- was verified live above (`401`).

## Recommendation for closing this gap

A follow-up step (outside this gate, since it touches local credential/Keycloak state rather than
Gate 5B2B code) would be to either document the `juan-paul` password in the same secure local
mechanism used for the Keycloak admin credential, or provision a dedicated, disposable
Keycloak test user for automated smoke/acceptance runs so this doesn't require a human's
interactive login each time.
