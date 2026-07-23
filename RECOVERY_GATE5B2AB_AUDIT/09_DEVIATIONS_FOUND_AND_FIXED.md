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

## Deferred (documented, not fixed in this gate)

### DEF1 — Inherited `CustomerDto` sensitive-field leak in `AllCustomers` search

- **Severity**: High
- **Source of truth**: Audit prompt § "broad customer lists do not include ID numbers,
  income, donor data, family detail or wishes."
- **Behaviour**: `Controllers/Customers/Queries/AllCustomers/AllCustomerController` returns
  `PaginatedList<CustomerDto>` where `CustomerDto` exposes `IDNumber`, `MonthlyIncome`,
  `DateOfBirth`, `RegisteredDonor`, `WillDonate` and `HighestEducation` in a broad list-shaped
  response.
- **Why deferred**: The endpoint predates Claude's Gate 5B2 work (present at `db4996a`
  baseline; unchanged through `8c7d214`). Fixing it requires changing an inherited API surface
  and every client caller (`CustomerListPage`, `CustomerProfilePage` search components, tests).
  That is out of scope for the "align 5B2A/5B2B with approved requirements" charter of this
  audit and belongs in a dedicated PII-hardening gate.
- **Recommended next step**: Create a `CustomerSearchListItemDto` for the list projection
  (Id/Broker/Assigned/Name/Country/Marital/IntakeStatus/DateCreated only). Keep the full
  `CustomerDto` for the authorized detail endpoint. Route all list callers through the new
  DTO.

### DEF2 — Old `CustomerAddPage.razor` "temporary Wishes dropdown" still exists

- **Severity**: Low
- **Source of truth**: Audit prompt § "Remove the temporary single Wishes dropdown from the
  final business workflow."
- **Behaviour**: `CustomerAddPage.razor` (at `/customer/add`) still contains the placeholder
  single-Wishes `<select>` and a comment describing it as "pending management approval".
- **Why the audit did not remove it**: The final business workflow (Will Intake) does not use
  `CustomerAddPage`. `NavMenu.razor` only exposes `intake/list` and `estate/list`. The old
  page still ships as a 5B1A demo/regression path that the customer-create repair (`22228dd`)
  is proven against. Removing it would break the 5B1A regression coverage. Deleting the
  temporary dropdown from that page would also require carefully re-wiring the demo
  submission flow. Better to schedule a dedicated cleanup gate.
- **Recommended next step**: Once a decision is made about whether the demo customer-create
  flow stays or is retired, either delete `CustomerAddPage.razor` entirely or replace its
  Wishes control with the structured `CustomerWishesRequest` shape (Burial/Cremation +
  Living Will + Memorial).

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
