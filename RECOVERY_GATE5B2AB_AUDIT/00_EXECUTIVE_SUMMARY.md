# Gate 5B2A/5B2B Conformance Audit — Executive Summary

**Audit branch:** `recovery/gate-5b2ab-conformance-audit`
**Cut from:** `e34186e docs: record task 12 browser acceptance sign-off`
**Inherited baseline:** `db4996a chore: preserve inherited wills application recovery baseline`
**Last trusted pre-Claude closure:** `8c7d214 test: close wills customer demo readiness`
**Audit date:** 2026-07-23
**Auditor:** Static conformance pass (no runtime tooling available; see 14 for the split).

## Environment constraint acknowledged up front

The audit ran in an environment with no `dotnet`, `docker`, or `psql`. That means:

- Part K (Validation) is provided as a runbook (`13_COMMANDS_RUN.md`) to be executed on the
  host. No test totals, build warnings, container health, or migration results in this document
  are asserted — only the code that would produce them.
- All fixes in Part J are minimum-scope and covered by unit-testable assertions. The behavioural
  integration tests already in `WillApp.Server.RecoveryTests` were reviewed for shape, not run.

Anything below that reads like a runtime claim is grounded in code inspection or existing
committed test files, not in a live execution.

## Verdict

Gate 5B2A (will intake) and Gate 5B2B (estate executor workflow) are, in the shape of the code
inspected, substantially conformant with the approved requirements:

- The 28-step executor checklist is present, ordered, and idempotently seeded.
- The three approved statuses (`ToDo`, `Done`, `NotApplicable`) are the exact enum set — no
  `InProgress`.
- Progress excludes `NotApplicable` and returns a defined-neutral (`null`) when the entire
  checklist is N/A.
- The two-independent Yes/No executor and organ-donor models are correctly enforced by
  `WillIntakeValidator`; Burial/Cremation are mutually exclusive and Living Will/Memorial are
  independent.
- Spouse is single-valued at the request-contract level; children are 0..n; empty shells are
  rejected; Maiden Name is never mandatory.
- Every 5B2B endpoint enforces `IRecordAuthorizationService`; actor identity is derived from
  the authenticated principal, never from client-supplied text.
- Optimistic concurrency (`RowVersion`) is enforced on Estate Matter and Checklist Item updates.
- History is append-only through ordinary code paths — no update or delete of `ChecklistItemHistory`.
- Migrations are additive and idempotent (`CREATE ... IF NOT EXISTS`, `ADD COLUMN IF NOT EXISTS`,
  `DROP NOT NULL`); no destructive statements.

Deviations found and remedied in this audit — full detail in `09_DEVIATIONS_FOUND_AND_FIXED.md`:

1. **Seed wording drift.** Eight of the 28 checklist steps had notes that had drifted from the
   audit prompt's confirmed wording. **Fixed** in `ExecutorChecklistTemplateV1Catalog.cs`; new
   test `ChecklistTemplateSeedNotesMatchApprovedPromptWording` locks the exact strings.
2. **Status display strings.** The server serialized enum names ("ToDo" / "NotApplicable")
   instead of the approved management labels ("To Do" / "Not Applicable"). **Fixed** by adding
   `ChecklistItemStatusText` beside the enum and routing `EstateMatterController.StatusText`
   through it. Test `ChecklistItemStatusTextMapsEnumNamesToApprovedDisplayLabels` locks it in.
3. **Missing ChecklistTemplateGuard.** The `ChecklistTemplate` entity documented an enforcement
   class that did not exist. **Fixed** by adding `DataAccess/Recovery/ChecklistTemplateGuard.cs`
   with the promised `HasBeenInstantiatedAsync` / `ThrowIfInstantiatedAsync` methods.
4. **Workbooks not gitignored.** The three management workbooks sit in the repo root but were
   not in `.gitignore`. **Fixed**: `.gitignore` now excludes them plus `.claude/`/`.agents/`.
5. **12_REMAINING_LIMITATIONS.md dirty edit preserved.** The uncommitted Keycloak-`sub`-drift
   hazard note added on the branch is legitimate content and has been left in place for commit.

Deferred (documented, not remediated in this gate):

- **Inherited `CustomerDto` PII leak.** The `Customer/all` (advanced-search) endpoint returns
  `CustomerDto` which includes `IDNumber`, `MonthlyIncome`, `DateOfBirth`, `RegisteredDonor`,
  `WillDonate`. This predates Claude's work (it was inherited from the original code) and Gate
  5B2A/5B2B did not introduce it — the new `WillIntakeController.List` already uses a minimal
  projection. Recorded in `07_SECURITY_AND_AUTHORIZATION_AUDIT.md` and `14_REMAINING_LIMITATIONS.md`.
- **Old `CustomerAddPage.razor` still exists.** The temporary single-Wishes-dropdown page at
  `/customer/add` from Gate 5B1A remains in the tree. It is no longer linked from the primary
  nav (`NavMenu` only exposes `intake/list` and `estate/list`) and is not the "final business
  workflow" the audit prompt referred to. Left in place as a 5B1A demo/regression path.
- **Container network egress.** Previously observed API-container egress issue is a staging
  blocker; not touched in this gate.

## Non-negotiable boundaries honoured

Target framework remains net8.0 (server, client, and recovery tests). No second ORM, second
API framework, or replacement identity system introduced. No historical Postgres or Keycloak
touched. AWS S3 and production email disabled. Staging not deployed. No real customer data used.
The estate-fee calculator was intentionally not implemented. No statutory deadlines, thresholds
or fee percentages are automated — the management-supplied values are stored as explanatory
notes only.

## Where to go next

- Requirement-by-requirement traceability: `04_GATE5B2A_TRACEABILITY.md`,
  `05_GATE5B2B_TRACEABILITY.md`.
- Full deviation inventory: `09_DEVIATIONS_FOUND_AND_FIXED.md`.
- What still needs to be executed on the host: `13_COMMANDS_RUN.md`.
- What is deliberately not solved by this audit: `14_REMAINING_LIMITATIONS.md`.

## Formal closure

Gate 5B2A and Gate 5B2B are formally closed under **Gate 5B2AB.2**
(`RECOVERY_GATE5B2AB2/00_FINAL_CLOSURE_SUMMARY.md`), which resolved the stale live checklist-
template wording noted in `14_REMAINING_LIMITATIONS.md` via a new template version rather than an
in-place edit, completed the intake-history lifecycle, and ran the runtime verification this audit
could only script (`13_COMMANDS_RUN.md` Section B.11) rather than fully execute. This does not
retroactively change any finding above — the limitations this audit identified were real at the
time and are recorded as such; see `RECOVERY_GATE5B2AB2/11_REMAINING_LIMITATIONS.md` for what
still remains open after closure (notably, the interactive browser walkthrough).
