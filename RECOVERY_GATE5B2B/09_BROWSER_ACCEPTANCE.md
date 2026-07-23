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

## Interactive browser acceptance -- Task 12 completed

Status: **Complete**
Completed by: Obi-Juan (only1obijuan@gmail.com)
Date: 2026-07-23
Scenario source: `RECOVERY_GATE5B2B/archive/BROWSER_ACCEPTANCE_WALKTHROUGH.md` (archived here under
Gate 5B2AB.2; path at the time of this sign-off was `RECOVERY_GATE5B2B/BROWSER_ACCEPTANCE_WALKTHROUGH.md`)

All 16 steps of the Task 12 synthetic scenario were executed in order against the local
Docker-Recovery stack and signed off in-session:

1. Login through Keycloak as the local `elevate-protector` realm user -- passed.
2. Open a synthetic submitted customer -- passed.
3. Create an Estate Matter from the customer profile -- passed (using the new
   "Create Estate Matter" entry point added by commit `2bf9447`).
4. Verify exactly 28 ordered checklist steps -- passed.
5. Verify all initial statuses are "To Do" -- passed.
6. Mark one item Done, with effective date and note -- passed.
7. Mark one item Not Applicable with a required reason (blank reason correctly rejected) -- passed.
8. Confirm Date and By Who display resolved names, not raw GUIDs -- passed.
9. Confirm colours (green Done, orange Not Applicable, red To Do) -- passed.
10. Confirm written status remains visible on every row regardless of colour -- passed.
11. Verify progress recalculates correctly (Not Applicable excluded from applicable denominator) --
    passed.
12. Open item history and confirm append-only entry with actor and timestamp -- passed.
13. Reload and confirm persistence of status, N/A reason, and history -- passed.
14. Attempt access with an unauthorized second user -- correctly denied (no partial render, no
    stack trace) -- passed.
15. No blocking console errors observed -- passed.
16. Network traffic remained on approved local endpoints only (no external hosts) -- passed.

### Session context

Preconditions for this walkthrough were established during the same session:

- The `juan-paul` application-realm password was reset through the Keycloak admin console (using
  a temporary master administrator provisioned via `kc.sh bootstrap-admin user`, then removed).
  Password not persisted -- consistent with the repository practice documented in
  `RECOVERY_GATE3A/14_KEYCLOAK_ADMIN_ACCESS.md`.
- An `account` row was inserted for the current `juan-paul` Keycloak subject
  (`0fb87f30-68e8-4414-b20e-5b95d7293642`) after it was found to diverge from the seeded
  `WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID` (`1d8a851c-7f1d-4c05-a9aa-0cffb0df53e9`). This unblocked
  Will Intake customer creation (which had been failing on `FK_customer_account_created_by`) and
  is captured as a known hazard for future recoveries -- see `12_REMAINING_LIMITATIONS.md`.
- A synthetic `Broker` `account_type` and `SmartSure Test` `account` row were inserted so the
  customer create flow's responsible-broker dropdown would populate.

### Out-of-scope defects observed during acceptance (do not block this gate)

- Submit action on both Customer Add and Will Intake screens hangs the client until refresh,
  though the record is saved server-side. Pre-existing client-side response-handling bug,
  belongs to a future defect gate.
- The legacy Customers section does not display the new `IntakeStatus` (only Will Intake does).
  Belongs to the customer/will-intake convergence gate noted in `12_REMAINING_LIMITATIONS.md`.

Both defects are reproducible and captured -- they are explicitly out of Gate 5B2B scope.
