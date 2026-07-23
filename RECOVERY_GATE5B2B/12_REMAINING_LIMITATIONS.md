# Gate 5B2B -- Remaining Limitations

Per the gate's non-negotiable rules, the following are explicitly **out of scope** and were not
built:

- **No estate-fee calculator.** The 3.5%/6% executor fee figures on step 26 are inert note text.
- **No automated legal advice.** `EstateMatterResponse.LegalReviewDisclaimer` states this
  explicitly and is rendered persistently in the UI.
- **No automatically calculated statutory deadlines.** The 14/30/15/21-day figures in template
  notes are never turned into computed due dates, and nothing blocks checklist progression based
  on elapsed time.
- **No production integrations.** No production S3, email, or identity system is connected by
  this gate; document evidence linking only references documents already present via the
  existing local document model.
- **No staging deployment.** All validation in this gate ran against the local
  `docker-compose.recovery.yml` stack only.
- **No historical estate-data migration.** No existing Customer/Flow rows were backfilled into
  Estate Matter or Checklist records; Estate Matters are only ever created going forward,
  explicitly, per customer.

## Scope choices worth flagging for the next gate

- **Checklist-item `AssignedTo` is not separately role-gated** from ordinary checklist access
  (only the *matter-level* owner reassignment is privileged-role-gated). If item-level assignment
  should also require a specific role, that is a follow-up decision, not an oversight -- see
  `05_AUTHORIZATION.md`.
- **No document upload UI was added** for the optional evidence link (`LinkDocument` only accepts
  an existing, already-authorized `documentId`); a picker UI for browsing a customer's existing
  documents from the checklist screen is a natural follow-up but was not built here to avoid
  expanding scope into the document system.
- **`ChecklistInstance` has no persisted progress-summary field**, by design (see
  `04_STATUS_AND_HISTORY.md`) -- if a future gate needs progress in a list/report context at very
  large scale, a maintained summary column (updated transactionally alongside transitions) would
  need to be introduced then, with the drift risk that implies.
- Template versioning beyond v1 (retiring v1, introducing v2, migrating in-flight matters) was
  designed for (the data model supports it) but not exercised in this gate, since only v1 exists.

## Known issues out of scope for this gate

Two previously-reported issues are explicitly **out of scope** for Gate 5B2B and were left
untouched by both the gate and its follow-up routing fix; they belong to a future convergence
gate that reconciles the will-intake, executor, and customer-profile flows as a whole:

- **Issue #1 -- hanging submit.** A reported hang on submit elsewhere in the application. Not
  investigated or touched here.
- **Issue #2 -- Customers section stale status.** The Customers list/section reportedly shows a
  stale status that doesn't reflect current state. Not investigated or touched here.

The `CustomerProfilePage` routing fix in this gate only replaced the Estate-Matter-entry-point
button and added the minimal `IntakeStatus` plumbing needed to gate it; it does not attempt to
address either of the above.

## Environment limitations encountered while validating this gate

- **Docker/Keycloak-backed authenticated smoke test and full interactive browser acceptance were
  not completed.** The recovery stack was genuinely built and run (all 6 containers healthy,
  schema/seed verified live against Postgres, unauthenticated 401 verified), but the
  `elevate-protector` realm application user (`juan-paul`) needed to obtain a bearer token has no
  password available in this session -- consistent with this repository's own practice of never
  persisting that credential in any file (`RECOVERY_GATE3A/14_KEYCLOAK_ADMIN_ACCESS.md`). Only
  the Keycloak *master-realm admin* credential is present locally, and that was confirmed
  insufficient for an application-realm token. Resetting the application user's password to
  work around this was deliberately not done, since it would mutate shared local sandbox state
  for a credential this session was not given. See `09_BROWSER_ACCEPTANCE.md` for the full
  breakdown of what was and wasn't verified as a result, and what stands in for it (30 new
  automated authorization tests plus a live 401 check).
- One transient `api` container restart occurred immediately after the image rebuild (before its
  Postgres dependency was up) -- a local orchestration timing issue, not a Gate 5B2B code issue;
  it self-resolved and did not recur.
- **Known hazard: Keycloak `sub` drift.** If the `elevate-protector` realm user's `sub` diverges
  from `WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID` (e.g. after a realm rebuild or a "Create user" instead
  of "Reset password" in the admin console), the Will Intake `CreateDraft` endpoint will fail with
  `FK_customer_account_created_by` on the first submission. Recovery: `INSERT INTO account (id,
  ...) VALUES ('<current-sub>', ...)` rather than trying to change the Keycloak `sub`. Observed
  2026-07-23.

See `11_COMMANDS_RUN.md` for the exact commands executed and their results.
