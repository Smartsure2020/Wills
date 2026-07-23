# 09 — Deviations Found and Fixed

Each row records: severity, source of truth, incorrect Claude behaviour, correction, files
changed, test proving the fix.

## Deviations fixed in this audit

### D1 — Checklist seed note wording drift (8 items)

- **Severity**: Medium (user-visible text drift, silent to compile/build)
- **Source of truth**: Audit prompt § 28-step list; also the workbook rows R014–R060 of the
  Executor Checklist Master sheet
- **Incorrect Claude behaviour**: `ExecutorChecklistTemplateV1Catalog` seeded note wording
  that had drifted from the audit prompt's confirmed strings on 8 of the 28 steps
  (differences: "In deceased's name" vs "In the deceased's name"; "in local newspaper" vs
  "in the local newspaper"; "assets and liabilities and names of beneficiaries" vs
  "assets, liabilities and beneficiaries"; two SAPS notes rewritten from "preserve as
  management wording pending clarification" to "as described in the management workbook";
  step 22/23/28 minor articles; wait-period phrasing on step 22/23).
- **Correction**: All 8 notes now match the audit prompt exactly.
- **Files changed**:
  `Will-Server-master/WillApp.Server/DataAccess/Recovery/ExecutorChecklistTemplateV1Catalog.cs`
- **Test proving the fix**:
  `RecoveryGate5B2BTests.ChecklistTemplateSeedNotesMatchApprovedPromptWording` (8 InlineData
  rows).
- **Follow-up caveat**: Because `SeedChecklistTemplateV1Async` returns early when the template
  already exists (Code+Version), pre-existing dev databases will still hold the old wording.
  The Part K runbook includes the drop-and-recreate step for recovery Postgres.

### D2 — Server serialized enum names instead of approved display labels

- **Severity**: Medium
- **Source of truth**: Audit prompt § approved status model ("Not Applicable", "To Do", "Done")
  and § "The status text must always remain visible."
- **Incorrect Claude behaviour**: `EstateMatterController.StatusText(ChecklistItemStatus)`
  returned `status.ToString()`, yielding "NotApplicable" / "ToDo" / "Done" in the response
  body. The client happened to render its own labels, but any downstream consumer of the API
  (audit tooling, history exports) would see the raw enum names.
- **Correction**: Added `ChecklistItemStatusText.For(...)` beside the enum and routed the
  controller's `StatusText` through it. Every server response now returns the approved
  wording.
- **Files changed**:
  - `Will-Server-master/WillApp.Server/DataAccess/Enums/ChecklistItemStatus.cs`
  - `Will-Server-master/WillApp.Server/Controllers/EstateMatters/EstateMatterController.cs`
- **Test proving the fix**:
  `RecoveryGate5B2BTests.ChecklistItemStatusTextMapsEnumNamesToApprovedDisplayLabels`.

### D3 — `ChecklistTemplateGuard` was referenced but did not exist

- **Severity**: Low (no active bug because no mutation endpoint exists in this gate — but a
  documented enforcement class was missing, so the "immutable once used" rule had no
  code-level home).
- **Source of truth**: `ChecklistTemplate.cs` XML comment: "Immutable once any ChecklistInstance
  references it (enforced in application code, not schema: see ChecklistTemplateGuard)".
- **Incorrect Claude behaviour**: The named class did not exist anywhere in the tree.
- **Correction**: Added `DataAccess/Recovery/ChecklistTemplateGuard.cs` with:
  - `HasBeenInstantiatedAsync(context, templateId, ct)` — pure query.
  - `ThrowIfInstantiatedAsync(context, templateId, ct)` — defensive throw for any future code
    path that attempts to modify an instantiated template.
- **Files changed**:
  - New: `Will-Server-master/WillApp.Server/DataAccess/Recovery/ChecklistTemplateGuard.cs`
- **Test proving the fix**:
  `RecoveryGate5B2BTests.ChecklistTemplateGuardClassExistsBesideTheDocumentedPromise`.

### D4 — Management workbooks not gitignored

- **Severity**: High (one `git add .` would have committed personal-data-shaped material into a
  public-ish repo, and the audit prompt explicitly forbids committing the workbooks).
- **Source of truth**: Audit prompt § "The workbooks must remain outside Git." and § "Do not
  commit workbooks".
- **Incorrect state**: `Database - Required Fields & Flow.xlsx`, `Estate Fees Calculator -
  Presenting Tool.xlsx`, and `Executor Checklist - To wind up an Estate.xlsx` were present in
  the repo root and not covered by `.gitignore`. `git check-ignore` returned nothing for them.
- **Correction**: Extended `.gitignore` with explicit filename entries plus catch-all
  `*.xlsx`, `*.xls`, `*.xlsm`. Also added `.claude/`, `.agents/`, `.codex/` to prevent local
  agent state leakage.
- **Files changed**: `.gitignore`
- **Test proving the fix**: Manual verification via `git check-ignore -v ...` returned matching
  patterns; workbooks no longer appear in `git status`.

### D5 — Legitimate `12_REMAINING_LIMITATIONS.md` edit preserved for commit

- **Severity**: Informational (already legitimate, but needed to survive the audit branch cut).
- **Source of truth**: Author intent — the note documents a real Keycloak-`sub`-drift hazard.
- **Correction**: Left the modification in place; the audit branch was cut from the tip after
  the change was made, so `git status` still shows it as `M`. It is committed together with
  the audit deliverables.
- **Files changed**: `RECOVERY_GATE5B2B/12_REMAINING_LIMITATIONS.md`
- **Test proving the fix**: N/A (documentation).

## Remediated 2026-07-23 (previously deferred, now fixed and live-verified)

The user reviewed this audit's deferred/confirmed findings and judged several too lenient for a
gate this close to demo/staging. All six items below were fixed (or, for item 6, confirmed
correct) in this pass, built, covered by new unit tests (`RecoveryGate5B2ABTests.cs`), and then
*actually exercised against the live recovery stack* — not just read from source — because that
is exactly the distinction the user was pushing for ("a validator ignoring the fields is not
enough"). Live verification caught one real bug the unit tests alone did not (see item 7 below).

### R1 (was DEF1) — `AllCustomers` search leaked ID number, DOB, income, donor data

- **Severity**: High.
- **Fix**: New `CustomerListItemDto` (`Id`, `FirstName`, `LastName`, `Broker`, `Country`,
  `IntakeStatus`, `DateCreated` only). `CustomersPagedQuery` and `AllCustomerController` now
  return `PaginatedList<CustomerListItemDto>` instead of the full `CustomerDto`. Full sensitive
  fields remain available only via the authorized, per-record `Customer/Get` endpoint
  (`CustomerDetailQuery` / `MapToDetailedCustomerDto`), unchanged.
- **Client**: `CustomerCard`/`CustomerListPage` updated to the new minimal model; the card no
  longer shows email/phone for the broad list (click through to the profile for that).
- **Live-verified**: `GET /api/Customer/AdvancedSearch` on the running stack returns exactly
  `{id, firstName, lastName, broker, country, intakeStatus, dateCreated}` — no `idNumber`,
  `monthlyIncome`, `isSmoker`, `dateOfBirth`, `registeredDonor`, or `willDonate`.

### R2 (was DEF2) — Legacy `/customer/add` page was a second functional creation workflow

- **Severity**: Low/Medium (the "do not leave two functional workflows" framing raised this
  above a pure cosmetic issue).
- **Fix**: `CustomerAddPage.razor`/`.razor.cs` gutted to a pure redirect to
  `GoToWillIntakeCreate()` (`/intake/create`); its orphaned `.razor.css` deleted. The
  `CustomerListPage` "Add" buttons (desktop and mobile) now call `GoToWillIntakeCreate()`
  directly instead of routing through the legacy page at all. The old `AddCustomerController`
  API endpoint is left in place (nothing else references it) but is no longer reachable from
  any UI path — see the remaining-limitations note on formally retiring it.
- **Tests**: the four Gate 5B1A/5B1A1 tests that asserted specifics of the legacy form's
  internals were replaced with tests asserting the retirement (redirect present, legacy
  double-submit-guard code gone, orphaned CSS file deleted).

### R3 — Smoker status forced a non-null bool (silently defaulted unanswered to Non-Smoker)

- **Severity**: Medium (a data-integrity/consent-accuracy issue, not a security leak).
- **Fix**: `Customer.IsSmoker`, `WillIntakeCreateRequest.IsSmoker`, and `WillIntakeResponse
  .IsSmoker` are now `bool?`. The client UI's forced two-option `<select>` (which could never
  represent "not answered") was replaced with a radio pair mirroring the existing
  `RegisteredDonor`/`WillDonate` tri-state pattern already used elsewhere in the same form —
  neither radio is checked until the user picks one. Legacy `CustomerDto` (used by the
  unrelated add-customer/detail flows) intentionally stays non-nullable; the mapping layer
  coerces `?? false` only at that boundary, since that flow always sets an explicit value.
- **Migration**: `Migration_Gate5B2AB.sql` relaxes `customer.is_smoker` to nullable
  (idempotent `DROP NOT NULL`).
- **Live-verified**: created and validated-for-review a full will-intake draft without ever
  setting `IsSmoker` — it stayed `null` through `Get`, was not required by
  `WillIntakeValidator.ValidateForSubmission` (correctly, per the approved "0..n"/optional
  framing), and was not coerced to `false`.

### R4 — `checklist_template.effective_from` was invented from the seed timestamp

- **Severity**: Medium (a false-provenance issue — implies management/legal approval as of an
  install date nobody actually set).
- **Fix**: `ChecklistTemplate.EffectiveFrom` is now `DateTime?`; `RecoveryDatabaseBootstrap`
  seeds it as `null` instead of `DateTime.UtcNow`. `DateCreated` (the actual seed timestamp)
  and `ApprovalStatus = ManagementSupplied` are unchanged — they already correctly describe
  what happened (seeded, management-supplied, not independently legally verified) without
  overclaiming an effective date.
- **Migration**: `Migration_Gate5B2AB.sql` relaxes `checklist_template.effective_from` to
  nullable (idempotent `DROP NOT NULL`).

### R5 — Other-executor name/relationship could go stale if the client didn't clear them

- **Severity**: Medium (data-integrity — the client already clears these correctly today, but
  nothing on the server enforced it).
- **Fix**: `WillIntakeController.ApplyRequestToCustomer` now forces
  `OtherExecutorName`/`OtherExecutorRelationship` to `null` server-side whenever
  `OtherExecutorNominated` is anything but `true`, regardless of what the request body
  contains. The server is now authoritative; it no longer depends on well-behaved client
  input.
- **Live-verified with a deliberately adversarial request**: set `OtherExecutorNominated:
  true` with a name/relationship, saved; then sent `OtherExecutorNominated: false` while
  **still including** the old name/relationship in the request body (simulating a buggy or
  malicious client that fails to clear them) — the server nulled both fields anyway. Confirmed
  via `Get` immediately after.

### R6 — Ready for Review: confirmed already correct, not a fix

- On inspection (and now live verification), `ValidateForReview` already sets
  `customer.IntakeStatus = IntakeStatusReadyForReview` and calls `SaveChangesAsync` when
  validation passes and the record is currently `Draft` — this is a genuine persisted status
  change, not merely a validation result. **Live-verified**: submitted a fully valid draft to
  `ValidateForReview`, got `{isValid: true}`, then `Get` showed `intakeStatus: 1`
  (`ReadyForReview`) persisted. No code change was made for this item; a new test
  (`ValidateForReviewPersistsReadyForReviewOnSuccessRatherThanOnlyValidating`) locks in the
  behavior.

### R7 — Post-submission edits had no audit trail (only an `UpdatedAt` bump)

- **Severity**: High (explicit Gate 5B2A specification requirement, previously unimplemented).
- **Fix**: New append-only `customer_intake_history` table / `CustomerIntakeHistory` entity,
  written on `Submit` (previous/new status, actor, timestamp), `Reopen` (same), and
  `UpdateDraft` when the record has ever been submitted before (previous/new status, actor,
  timestamp, and a `ChangeSummary` listing which scalar fields changed — an explicitly approved
  alternative to a full field-level previous/new-value log). New authorized
  `GET /api/WillIntake/History?intakeId=` endpoint to read it back, gated by the same
  `CanAccessCustomerAsync` check as every other intake endpoint.
- **A real bug found only by live testing, not by the unit tests**: the first implementation
  gated the post-submission-edit history write on `customer.SubmittedAt.HasValue` — but
  `Reopen()` clears `SubmittedAt` back to `null`, so by the time an edit-after-reopen reached
  `UpdateDraft`, the flag was already false and no history row was written for the edit. The
  9 new source-level unit tests all passed anyway, because they only asserted the code
  *mentioned* the right symbols, not that the runtime logic was actually reachable. Running
  the real Submit → Reopen → Edit → History sequence against the live stack caught it
  immediately (History showed only 2 entries, not 3). Fixed by keying off whether any
  `CustomerIntakeHistory` row already exists for the customer instead (append-only history is
  never cleared by `Reopen`, unlike `SubmittedAt`). Re-verified live after the fix: all three
  entries (`Submitted`, `Reopened`, `Fields changed: ContactNumber`) now appear, each with
  actor account id, display name, and timestamp.

### DEF3 — DateTime.Now vs DateTime.UtcNow inherited style mismatch

- **Severity**: Low
- **Where**: `WillIntakeController` writes `DateTime.Now` for `Customer.DateCreated`,
  `.SubmittedAt`, `.UpdatedAt`. `EstateMatterController` uses `DateTime.UtcNow` consistently.
  The mismatch is inherited from the pre-Claude `AddCustomer` command style.
- **Why deferred**: Fixing it in isolation would silently shift customer timestamps on the
  next update; a proper fix requires a data migration decision. Recorded here for future
  clean-up.

### DEF4 — Unbounded `Children` collection size

- **Severity**: Low
- **Where**: `WillIntakeCreateRequest.Children` (`List<ChildRequest>`).
- **Recommended cap**: 20. Not applied in this gate because the approved requirement is
  "0..n" without an explicit ceiling and imposing one now would be an invented policy.

### DEF5 — API-container network egress

- **Severity**: Medium (staging blocker)
- **Where**: Documented in `RECOVERY_GATE5B2B/12_REMAINING_LIMITATIONS.md`.
- **Why deferred**: Fixing egress rules risks breaking the current local development stack;
  the audit prompt explicitly asks to record it as a staging blocker rather than change network
  layout in this gate.

## Not deviations (intentional design confirmed)

- **`estate_matter` schema does not enforce one-per-customer**. This matches the audit
  prompt: "The data model must support more than one Estate Matter per Customer, even if
  normal use initially creates one." Application-layer duplicate guard is correct.
- **Progress persisted as calculated, not denormalized**. Matches the audit prompt: "progress
  summary or calculated progress". Calculated eliminates staleness.
- **`ChecklistItemHistory.PreviousStatus` is nullable**. Correct — a legitimate first
  transition from the auto-created ToDo state does not need a previous status entry, and
  history is authoritative from the first user-driven change.
- **`estate_matter.status` is not the workflow "In Progress" step**. Correct — the estate
  matter's own status is `Open`/`Closed`; the checklist items carry `ToDo`/`Done`/`NotApplicable`.
  These are separate axes and neither invents an `InProgress` value.
