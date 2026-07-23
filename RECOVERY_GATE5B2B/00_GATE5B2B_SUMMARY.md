# Gate 5B2B -- Summary

> **Formally closed under Gate 5B2AB.2** — see `../RECOVERY_GATE5B2AB2/00_FINAL_CLOSURE_SUMMARY.md`.
> This document describes the gate as originally implemented; it is not rewritten to reflect later
> fixes. Notably, the version-1 template wording issue described in the Gate 5B2AB audit
> (`../RECOVERY_GATE5B2AB_AUDIT/14_REMAINING_LIMITATIONS.md`) was resolved by adding a version 2,
> not by editing version 1 — see `../RECOVERY_GATE5B2AB2/01_TEMPLATE_VERSION_2.md`.

## Scope

Implements a separate **Estate Matter** record per Customer and a versioned, auditable
28-step executor administration checklist that can be instantiated, assigned, progressed and
audited. Branch: `recovery/gate-5b2b-estate-executor-workflow`, based on Gate 5B2A commit
`fde784612e2dca2bb9d040fbda3af5646ade42e9` on `recovery/gate-5b2a-will-intake`.

## What was built

- New data model: `EstateMatter`, `ChecklistTemplate`, `ChecklistTemplateItem`,
  `ChecklistInstance`, `ChecklistInstanceItem`, `ChecklistItemHistory`, `ChecklistItemDocument`
  (7 new tables, additive-only, `Migration_Gate5B2B.sql`).
- Approved version-1, 28-step executor checklist template, seeded idempotently.
- `EstateMatterController` (create / get / list / assign owner / close / reopen / transition
  checklist item / item history / link an existing authorized document).
- Record-level authorization extensions: `CanAccessEstateMatterAsync`,
  `CanAccessChecklistItemAsync`.
- Blazor pages: `EstateMatterListPage`, `EstateMatterDetailPage`, with the executor checklist UI
  (status colours + always-visible status text, Date, By Who, notes, N/A reason, history).
- `RecoveryGate5B2BTests.cs` -- 30 new test cases (see below for 5 more added by the follow-up fix).

## Follow-up fix: CustomerProfilePage routing gap

The initial gate landed `EstateMatterListPage`/`EstateMatterDetailPage` but nothing in the
application actually routed to them -- `CustomerProfilePage.razor` still only offered the old,
Flow-based "Start Executor Flow" button. Fixed in commit `fix: route customer profile to new
estate matter flow`:

- `CustomerProfilePage` now shows a **"Create Estate Matter"** button, gated solely on
  `Customer.IntakeStatus == IntakeStatus.Submitted`, which `POST`s to `/api/EstateMatter/Create`
  and navigates to the new matter's detail page.
- If the customer already has one or more Estate Matters, links to each are shown alongside the
  create button.
- The old "Start Executor Flow" button/trigger was removed from the profile page; the underlying
  `StartExecutorFlow` method, its "Assign Flow" modal, and the server's
  `/api/Flow/CreateControl` endpoint were **not** touched (additive-only) -- they are simply no
  longer reachable from this page.
- `CustomerDto` (server and client) gained an additive `IntakeStatus` field so the client can
  gate the button.
- 5 more tests were added to `RecoveryGate5B2BTests.cs` (119 total now), following this
  codebase's established source-verification convention rather than a component-rendering
  harness (no bUnit is set up in this repo).

## What was explicitly NOT built (per the gate's non-negotiable rules)

- No estate-fee calculator.
- No automated legal advice.
- No automatically calculated statutory deadlines.
- No production storage/email/identity integrations.
- No staging deployment.
- No migration of historical estate data.

## Key decisions

- **Do not reuse the generic Flow/FlowControl/FlowItem infrastructure** -- see
  `01_ESTATE_MATTER_MODEL.md` for the reasoning. New, dedicated tables were used instead.
- **No persisted progress-summary column** on `ChecklistInstance` -- progress is always computed
  from `ChecklistInstanceItem` rows at read time. See `04_STATUS_AND_HISTORY.md`.
- **No template-edit endpoint exists at all** in this gate, so a used template version is
  implicitly immutable; changing the checklist requires a new template version in a future gate.

See `10_FILES_CHANGED.md` for the full file list and `11_COMMANDS_RUN.md` /
`08_TEST_RESULTS.md` for what was actually executed and verified in this environment.
