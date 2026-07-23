> **HISTORICAL PLANNING DOCUMENT.** This is the original Gate 5B2B brief as issued before
> implementation. Gate 5B2B was implemented, then audited and remediated under Gate 5B2AB
> (see `../../RECOVERY_GATE5B2AB_AUDIT/` and commit `3052a2a`), and formally closed under
> Gate 5B2AB.2 (see `../../RECOVERY_GATE5B2AB2/00_FINAL_CLOSURE_SUMMARY.md`). Some details
> below (branch names, commit placeholders, template version) are superseded by what was
> actually built. Kept for provenance only — do not treat as a current spec.

# Gate 5B2B — Estate Matter and Executor Administration Workflow

**Baseline branch:** `recovery/gate-5b2a-will-intake`
**Gate 5B2A commit:** `<INSERT_GATE_5B2A_COMMIT>` *(replace with the SHA printed after committing pending 5B2A work with message `feat: implement structured wills intake`)*
**New branch to create:** `recovery/gate-5b2b-estate-executor-workflow`

---

## PRIMARY OBJECTIVE

Implement a separate Estate Matter record and a versioned 28-step executor checklist that can be instantiated, assigned, progressed and audited.

This gate must **not** implement:

- the estate-fee calculator;
- automated legal advice;
- automatically calculated statutory deadlines;
- production integrations;
- staging deployment;
- historical estate-data migration without explicit mapping approval.

## ARCHITECTURE DECISION

Use a separate Estate Matter entity linked to the relevant customer.
Do not attach the operational executor checklist directly to Customer alone.

Recommended structure:

```
Customer
  └── Estate Matter
        ├── Checklist Instance
        ├── Checklist Items
        ├── Status History
        ├── Assigned Users
        ├── Notes
        └── Evidence Metadata
```

Allow the data model to support more than one Estate Matter per Customer, even if normal business use initially creates one.

## NON-NEGOTIABLE RULES

1. Stay on .NET 8.
2. Use additive migrations only.
3. Preserve Gate 4A/4B authorization.
4. Preserve Gate 5B2A will-intake behavior.
5. Use a versioned checklist template.
6. Do not hardcode the checklist only in the UI.
7. Do not treat management-supplied legal periods and fee percentages as independently verified legal facts.
8. Do not calculate statutory due dates in this gate.
9. Do not implement the estate-fee calculator.
10. Do not connect production storage, email or identity systems.
11. Use synthetic data only.
12. STOP after Gate 5B2B verification and human acceptance preparation.

## APPROVED STATUS MODEL

Each checklist item must have exactly one status:

- Not Applicable
- To Do
- Done

Display treatment:

- Not Applicable: orange
- To Do: red
- Done: green

The written status must always remain visible. Do not rely on colour alone.
Do not add In Progress.

Each checklist item must include:

- Status
- Date
- By Who

Recommended interpretation:

- Date represents the effective date recorded for the selected status/action.
- By Who represents the authenticated user responsible for the recorded transition.
- Store actor user ID, not only display text.
- Resolve current display name separately.

Also support:

- optional notes;
- N/A reason when Not Applicable;
- optional assigned user;
- audit history.

Do not allow the client to freely submit another user's display name as the authoritative actor.

## APPROVED 28-STEP TEMPLATE

Seed the following exact ordered management template as version 1.

1. Obtain — Copy of Death Certificate
2. Register — The death
3. Confirm — Signed Will on record
4. Confirm — Appointment as Executor
5. Close — Bank accounts
   Note: In deceased's name
6. Confirm — The value of the Estate
   Note: If above or below R250,000
7. Register — The Deceased Estate
   Note: J94 Death Notice to the Master of the High Court within 14 days
8. Apply — For Letters of Executorship
   Note: To the Master of the High Court
9. Conduct — A Family meeting
10. Receive — Letter of Executorship
    Note: From the Master of the High Court
11. Confirm — Open an Estate bank account
    Note: If the Estate has cash of more than R1,000
12. Pay — Ongoing expenses and debts
13. Report — The Estate to SARS
    Note: Submit tax returns and pay CGT
14. Collate — All relevant documents
    Note: Including agreements, certificates and court orders
15. Verify — All policies
    Note: Including funeral, life and investments
16. Advertise — The Estate
    Note: Section 29 advert in local newspaper and Government Gazette; potential creditors to register claims; management-supplied waiting period of 30 days
17. Check — SAPS
    Note: Criminal-record or related check; preserve as management wording pending clarification
18. Check — SAPS
    Note: Firearm-register or related check; preserve as management wording pending clarification
19. Check — Credit Bureau
20. Check — NATIS
21. Prepare — Liquidation and Distribution Account
    Note: Complete list of all assets and liabilities and names of beneficiaries
22. Lodge — Liquidation and Distribution Account with the Master
    Note: Master gives permission for account to be advertised; management-supplied waiting period of 15 days
23. Advertise — Liquidation and Distribution Account
    Note: Section 35 advert in local newspaper and Government Gazette; lie open for inspection at Magistrate's Court for management-supplied period of 21 days
24. Obtain — Release from SARS
    Note: Confirm all outstanding taxes have been paid
25. Pay — Creditors
26. Charge — Executor Fee
    Note: Management-supplied maximum of 3.5% excluding VAT and 6% of income, rent or dividends collected
27. Pay — Heirs and Beneficiaries
    Note: Signed acquittance as verification
28. Apply — To the Master for discharge of duties
    Note: Master issues filing slip and discharge certificate

Correct obvious spelling in the display text while preserving the original management wording in template-source documentation.

## LEGAL BOUNDARY

The following are management-supplied and are not independently verified in this gate:

- 14 days;
- 30 days;
- 15 days;
- 21 days;
- R1,000 threshold;
- R250,000 threshold;
- 3.5% executor fee;
- 6% income/rent/dividend fee.

Store them as explanatory notes or versioned unverified rule metadata.

Do not:

- automatically calculate legal deadlines;
- block progression based on these periods;
- calculate executor fees;
- present them as legal advice;
- claim that they are currently authoritative.

Display an appropriate internal disclaimer.

## TASK 1 — BASELINE

Confirm:

- Gate 5B2A commit exists;
- branch is clean;
- all Gate 5B2A tests pass;
- current customer authorization model;
- current generic Flow/FlowItem infrastructure;
- whether inherited flow tables can be reused safely.

Document the decision to reuse, extend or supersede inherited flow infrastructure.
Do not force the new workflow into an unsuitable inherited model merely to reduce migration size.

## TASK 2 — DATA MODEL

Implement:

**EstateMatter:**
- ID
- Customer ID
- Matter reference
- Status
- Opened date
- Closed date
- Assigned owner
- Created/updated metadata
- concurrency token/version

**ChecklistTemplate:**
- ID
- stable code
- version
- title
- effective-from date
- retired/superseded metadata
- source/approval status
- immutable after use

**ChecklistTemplateItem:**
- template ID
- sequence number
- action verb
- title
- explanatory note
- legal-review status
- optional rule metadata
- active flag

**ChecklistInstance:**
- Estate Matter ID
- template version ID
- created metadata
- overall progress summary

**ChecklistInstanceItem:**
- template item reference
- status
- status date
- assigned user
- latest actor user ID
- notes
- N/A reason
- completed timestamp
- concurrency token/version

**ChecklistItemHistory:**
- instance item ID
- previous status
- new status
- actor user ID
- timestamp
- notes/reason
- request/correlation reference where available

Do not overwrite history when status changes.

## TASK 3 — MIGRATION AND SEEDING

Create additive migrations.
Seed the exact 28-step version-1 template idempotently.

Requirements:

- stable template code;
- explicit template version;
- sequence uniqueness;
- no duplicate steps after restart;
- no silent mutation of a template already used by an estate;
- later changes require a new template version;
- no automatic checklist creation for old customers;
- no mapping of existing generic Flow records without approved evidence;
- rollback instructions.

## TASK 4 — ESTATE MATTER WORKFLOW

Implement:

- Create Estate Matter for an authorized Customer.
- Select or automatically apply the current active executor template version.
- Create 28 instance items transactionally.
- View Estate Matter.
- List Estate Matters.
- Assign owner where authorized.
- Close/reopen Matter where authorized.
- Preserve checklist history.

Prevent duplicate accidental Matter creation through an explicit confirmation or conflict rule where appropriate, but do not prohibit multiple matters at schema level.

## TASK 5 — CHECKLIST TRANSITIONS

Allowed statuses:

- NotApplicable
- ToDo
- Done

Initial status:

- ToDo

Transitions must:

- record authenticated actor user ID;
- record timestamp;
- support an effective Date field;
- require N/A reason for Not Applicable;
- clear or consistently preserve completion fields when moving away from Done;
- add a history row;
- use optimistic concurrency;
- reject unauthorized transitions;
- return safe conflicts for stale updates.

"By Who" must display the resolved authenticated actor or assigned user according to the UI label, but authoritative history must retain user IDs.

## TASK 6 — PROGRESS CALCULATION

Calculate progress without treating Not Applicable as incomplete.

Recommended:

- Applicable total = To Do + Done
- Completed total = Done
- Progress = Done / Applicable total

When all items are Not Applicable, display a defined neutral state rather than divide by zero.

Show counts:

- To Do
- Done
- Not Applicable
- applicable completion percentage

Do not implement amber/red/green as the only state indicator.

## TASK 7 — USER INTERFACE

Create:

**Estate Matter list:**
- matter reference;
- customer;
- owner;
- status;
- progress;
- opened date;
- last movement.

**Estate Matter detail:**
- summary header;
- customer link;
- assigned owner;
- checklist progress;
- ordered 28-step checklist;
- filters by status;
- visible legal-review disclaimer.

**Each checklist row/card must show:**
- step number;
- action;
- description;
- explanatory note;
- status text;
- status colour;
- Date;
- By Who;
- assigned user where applicable;
- notes;
- N/A reason;
- history access.

Required colours:

- Not Applicable: orange
- To Do: red
- Done: green

Use existing design tokens where possible and verify contrast.

Support:

- keyboard navigation;
- readable mobile layout;
- confirmation for status changes where data may be cleared;
- safe saving state;
- retry/error states;
- no duplicate status submissions.

## TASK 8 — AUTHORIZATION

Enforce:

- users may only view Estate Matters linked to Customers they are authorized to access, unless a privileged management role explicitly grants broader access;
- users cannot update another Matter without permission;
- assignment changes require an appropriate role;
- history cannot be edited or deleted through ordinary application paths;
- list endpoints expose minimum necessary data;
- cross-customer ID substitution is denied;
- direct checklist-item IDs cannot bypass Matter authorization.

Add focused authorization tests.

## TASK 9 — DOCUMENTS AND EVIDENCE

Do not enable production S3.

For this gate:

- support evidence metadata references only where compatible with the existing local document model;
- optionally link an existing authorized document to a checklist item;
- do not create an unrestricted file-upload system;
- do not store local absolute file paths in business records;
- preserve document authorization.

Full production storage remains a later gate.

## TASK 10 — TESTS

Add tests for:

**Template:**
- exactly 28 ordered steps;
- correct action/title/note content;
- idempotent seed;
- immutable used template;
- new version behavior.

**Matter:**
- create;
- list;
- detail;
- authorized customer linkage;
- duplicate request handling;
- transactional 28-item instantiation.

**Status:**
- initial To Do;
- To Do to Done;
- To Do to N/A;
- N/A reason required;
- transition history;
- actor and timestamp;
- stale concurrency conflict;
- no divide-by-zero progress;
- N/A excluded from applicable denominator.

**Authorization:**
- cross-user read denied;
- cross-user update denied;
- checklist-item ID substitution denied;
- privileged role behavior where applicable.

**Regression:**
- all Gate 5B2A tests;
- customer create/edit/submit;
- Gate 4A/4B security;
- recovery-only lookup behavior;
- local CSP and authentication.

## TASK 11 — VALIDATION RUN

Run:

- all tests;
- server build;
- RECOVERY_LOCAL client build;
- fresh migration;
- upgrade migration from Gate 5B2A;
- Docker rebuild/recreate;
- all six container health checks;
- authenticated Estate Matter API smoke;
- unauthorized API smoke;
- checklist transition smoke;
- template count/order verification;
- database history verification;
- external-endpoint scan.

Record all existing and newly introduced warnings separately.

## TASK 12 — HUMAN BROWSER ACCEPTANCE

Prepare a synthetic scenario:

1. Login.
2. Open a synthetic submitted customer.
3. Create an Estate Matter.
4. Verify exactly 28 ordered steps.
5. Verify all initial statuses are To Do.
6. Mark one Done.
7. Mark one Not Applicable with a required reason.
8. Confirm Date and By Who display.
9. Confirm colours:
   - orange N/A;
   - red To Do;
   - green Done.
10. Confirm written status remains visible.
11. Verify progress recalculates correctly.
12. Open item history.
13. Reload and confirm persistence.
14. Attempt unauthorized access with another user.
15. Confirm no blocking console errors.
16. Confirm requests remain within approved local endpoints.

Use synthetic data only.

## TASK 13 — DOCUMENTATION

Create:

```
RECOVERY_GATE5B2B/
  00_GATE5B2B_SUMMARY.md
  01_ESTATE_MATTER_MODEL.md
  02_CHECKLIST_TEMPLATE_V1.md
  03_MIGRATION_AND_SEEDING.md
  04_STATUS_AND_HISTORY.md
  05_AUTHORIZATION.md
  06_EXECUTOR_UI.md
  07_LEGAL_REVIEW_BOUNDARY.md
  08_TEST_RESULTS.md
  09_BROWSER_ACCEPTANCE.md
  10_FILES_CHANGED.md
  11_COMMANDS_RUN.md
  12_REMAINING_LIMITATIONS.md
```

Clearly state:

- management-supplied timing, thresholds and fees remain legally unverified;
- no automatic statutory deadline calculation was implemented;
- no executor-fee calculation was implemented;
- no estate-fee calculator was implemented;
- no production document storage was enabled;
- no historical executor records were migrated;
- no staging deployment occurred.

## TASK 14 — COMMIT

Commit code, migrations, seeds, tests and documentation.

Do not commit:

- real estate information;
- real death certificates;
- real wills;
- credentials;
- tokens;
- database dumps;
- management workbooks;
- generated legal documents.

Suggested commit:

```
feat: implement estate executor workflow
```

## FINAL RESPONSE

Report:

1. Branch.
2. Git status.
3. Latest commit.
4. Estate Matter model.
5. Checklist template version and step count.
6. Status behavior.
7. Date and By Who behavior.
8. History and concurrency.
9. Progress calculation.
10. Authorization.
11. Migration and seed results.
12. Test totals.
13. Build warnings/errors.
14. Docker health.
15. Browser acceptance status.
16. External-isolation result.
17. Legal-review limitations.
18. Confirm calculator and staging were not implemented.
19. STOP and wait for approval.
