# 14 — Remaining Limitations

## Update 2026-07-23 (later) — Six audit findings remediated and live-verified

The user judged the static audit too lenient on six items and asked for either a real fix or a
live-verified confirmation. All six are done — see `09_DEVIATIONS_FOUND_AND_FIXED.md`'s new
"Remediated 2026-07-23" section (R1-R7) for full detail. Net effect on this file:

- **DEF1 and DEF2 below are no longer deferred** — both fixed (R1, R2). Removed from the
  deferred list; kept struck through immediately below for traceability with the rest of this
  document's history.
- **New deferred/scoped-out items from this pass**:
  - The legacy `POST /Customer/Add` API endpoint (`AddCustomerController`) was **not** deleted
    or blocked server-side — only its only UI caller (the now-retired `CustomerAddPage`) was
    removed. Nothing else in the client calls it, so it is unreachable in practice, but it
    still exists and would still work if called directly. Formally retiring the endpoint
    itself (410 Gone, or deletion) was judged more invasive than what was asked ("retire the
    page") and is left as a follow-up decision.
  - The post-submission-edit audit trail (R7) records a **change summary** (which scalar
    fields changed) rather than full field-level previous/new value pairs — this is one of the
    two forms the user explicitly said would satisfy the requirement ("Previous and new
    values, **or** an approved change summary"). Nested records (NextOfKin, Wishes, Spouse,
    Children) are not included in the diffed field set; only the top-level Customer scalar
    fields `ApplyRequestToCustomer` can change are covered.
  - Smoker status (R3) stays tri-state (`bool?`) only in the Will Intake vertical
    (`Customer.IsSmoker` entity, `WillIntakeCreateRequest`, `WillIntakeResponse`). The legacy
    `CustomerDto` (add-customer/detail flows) intentionally stays non-nullable `bool`, coerced
    with `?? false` at the mapping boundary — that flow always sets an explicit value today, so
    nothing is lost, but it means the tri-state guarantee does not extend to that older path.

## Update 2026-07-23 — Part K executed; new findings

The runtime gap below has been closed: Part K (`13_COMMANDS_RUN.md` Section B) was actually run
on the host on 2026-07-23 (see Section C there and the update at the top of
`10_TEST_AND_BUILD_RESULTS.md`). Two new items surfaced in the process:

- **Stale checklist-template seed text in the persistent local stack.** The running recovery
  stack's `postgres-app` Docker volume seeded its `checklist_template` row on 2026-07-22, before
  the D1 wording fix ("In deceased's name" → "In the deceased's name") landed in
  `ExecutorChecklistTemplateV1Catalog.cs`. `RecoveryDatabaseBootstrap.SeedChecklistTemplateV1Async`
  guards reseeding on `(Code, Version)`, so rebuilding/recreating the containers never revisits
  already-seeded rows — the fix is real and confirmed correct in two from-scratch disposable-DB
  probes, but the live local stack itself won't show it until an operator either wipes the
  `willapp-recovery_postgres_app_data` volume or a future gate ships a new template version.
  Deliberately **not fixed automatically** in this pass, since wiping that volume would also
  discard other local test data already in it (e.g. the pre-existing `smartsure.test@example.local`
  account) that this session didn't create and has no authority to discard unasked.

  **Closed in Gate 5B2AB.2** (`RECOVERY_GATE5B2AB2/01_TEMPLATE_VERSION_2.md` and
  `02_VERSION_1_PRESERVATION.md`) without wiping the volume: a new template version 2 was seeded
  with the corrected wording and version 1 was marked retired so new Estate Matters stop selecting
  it, while version 1's rows (including this stale note) remain exactly as they were — by design,
  since version 1 is already referenced by existing Estate Matters and is immutable once
  instantiated. The stale text on version 1 itself is permanent, not fixed; see
  `RECOVERY_GATE5B2AB2/11_REMAINING_LIMITATIONS.md` item 2.
- **The Part K runbook itself had more wrong than the four issues it was corrected for.**
  Beyond the env-file/demo-lookups-var/ports/worktree corrections, actually running it surfaced:
  the connection-string variable is `WILLAPP_DB_CONNECTION`, not `WILLAPP_APP_DB_CONNECTION`
  (confirmed via `ConnectionStringProvider.cs`); `--run-bootstrap-only` is not a real CLI flag
  (bootstrap runs automatically at startup, then the process blocks serving HTTP — there's no
  bootstrap-then-exit mode); the smoke-check endpoint paths (`/api/lookups/countries`,
  `/api/intake/draft`, `/api/estate/create`, `/api/estate/{id}`) were all wrong — the real routes
  come from `RouteProvider.cs`/`EndpointProvider.cs`; `RECOVERY_GATE5B2B/samples/intake-min.json`
  does not exist; and the API container's Debian-slim base image has no `netstat`/`ss` at all.
  All of these are now corrected in `13_COMMANDS_RUN.md` with the actually-working commands.

## Session-scoped limitations (original — now superseded above for anything executed)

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

- ~~**DEF1** — Inherited `CustomerDto` PII leak in `AllCustomers` search endpoint.~~ **Fixed
  2026-07-23** — see R1 in `09_DEVIATIONS_FOUND_AND_FIXED.md`.
- ~~**DEF2** — Old `CustomerAddPage.razor` still hosts the temporary single-Wishes dropdown.~~
  **Fixed 2026-07-23** — see R2 in `09_DEVIATIONS_FOUND_AND_FIXED.md`.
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

- After the follow-up gate that adds the HTTP-level behavioural tests.
- After any change that touches the checklist template wording, the status enum, the
  authorization model, or the migration scripts.
