# 14 — Remaining Limitations

## Session-scoped limitations (this audit)

- **No .NET / Docker / PostgreSQL runtime** in the audit environment. All of Part K
  (Validation) is a runbook (`13_COMMANDS_RUN.md`), not an executed result. Build warnings,
  test counts, migration outputs, container health, and browser acceptance must be run and
  recorded by the host operator.
- **No headless browser** available for automated acceptance. The manual walkthrough script in
  `11_BROWSER_ACCEPTANCE.md` is the substitute.

## Repository state

- **Workbooks are in the repo root** (`Database - Required Fields & Flow.xlsx`,
  `Estate Fees Calculator - Presenting Tool.xlsx`, `Executor Checklist - To wind up an
  Estate.xlsx`), where the audit prompt directs them to live at
  `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\management-requirements`. The audit
  has now gitignored them (D4), but the operator should still move them out of the repo tree
  and delete the copies here after confirming the external copies are current.

## Deferred product decisions

Recorded here so a future gate can pick them up cleanly. Each has a dedicated entry in
`09_DEVIATIONS_FOUND_AND_FIXED.md` under "Deferred".

- **DEF1** — Inherited `CustomerDto` PII leak in `AllCustomers` search endpoint. Predates
  Claude, but violates the "broad customer lists must not include ID numbers, income, donor
  data, family detail or wishes" rule in the audit prompt. Needs a `CustomerSearchListItemDto`
  projection.
- **DEF2** — Old `CustomerAddPage.razor` still hosts the temporary single-Wishes dropdown from
  Gate 5B1A. Not linked from the primary nav any more, but not deleted either. Requires a
  product call on whether the demo customer-create flow is retired.
- **DEF3** — `WillIntakeController` uses `DateTime.Now`; `EstateMatterController` uses
  `DateTime.UtcNow`. Inherited style mismatch. Standardization requires a data migration
  decision to be made cleanly.
- **DEF4** — `WillIntakeCreateRequest.Children` has no server-side cap. Approved requirement
  is "0..n" without a ceiling; imposing one now would be invented policy.
- **DEF5** — API-container network egress is a staging blocker; recorded in
  `RECOVERY_GATE5B2B/12_REMAINING_LIMITATIONS.md`.

## Behavioural test gaps

Detailed in `08_TEST_QUALITY_AUDIT.md`. In short: end-to-end HTTP coverage for the intake
draft→submit→reopen and estate-matter transition/history/authorization flows requires a
running PostgreSQL and was deferred. The existing recovery integration-test method is the
right vehicle for these; add them in a follow-up gate.

## Explicitly not implemented

Per audit prompt boundaries — these are correct, not omissions:

- The estate-fee calculator (workbook `Estate Fees Calculator - Presenting Tool.xlsx`) is not
  implemented in this gate.
- No statutory deadlines, thresholds, or fee percentages are automated.
- No minor-child fields, workflow, or UI (management workbook only has a heading with no
  approved fields).
- No staging deploy from this audit.
- No connection to production Keycloak or historical PostgreSQL.
- No AWS S3 or production email enabled.
- No `identity-manager` enabled.

## When to re-audit

- After DEF1 is remediated (PII projection).
- After the follow-up gate that adds the HTTP-level behavioural tests.
- After any change that touches the checklist template wording, the status enum, the
  authorization model, or the migration scripts.
