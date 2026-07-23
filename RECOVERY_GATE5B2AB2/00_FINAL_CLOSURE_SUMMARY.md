# Gate 5B2AB.2 — Final Closure Summary

**Branch:** `recovery/gate-5b2ab2-final-closure`
**Base commit:** `3052a2a` (fix: remediate six audit findings the static review was too lenient on)
**Date:** 2026-07-23

## Objective

Resolve the stale live checklist-template wording without mutating a used template, complete
browser/API acceptance evidence, verify the complete intake-history lifecycle, and formally close
Gate 5B2A/5B2B.

## What changed

1. **Checklist template version 2** (`EXECUTOR_28`, version 2) was added. It carries the same 28
   approved steps and the wording already locked by the Gate 5B2AB audit tests. Version 1 was
   never edited — it was only marked `RetiredAt` so new Estate Matters stop selecting it. See
   `01_TEMPLATE_VERSION_2.md` and `02_VERSION_1_PRESERVATION.md`.
2. **Customer-intake history** now covers all six lifecycle events (`DraftCreated`,
   `ReadyForReview`, `Submitted`, `Reopened`, `UpdatedAfterReopen`, `Resubmitted`). Two events
   (`DraftCreated`, `ReadyForReview`) were previously not written at all; a regression this
   introduced in `UpdateDraft`'s post-submission-edit detection was found and fixed in the same
   pass. See `03_INTAKE_HISTORY_LIFECYCLE.md`.
3. Two untracked planning documents inherited from Gate 5B2B (`GATE_5B2B_BRIEF.md`,
   `BROWSER_ACCEPTANCE_WALKTHROUGH.md`) were archived under `RECOVERY_GATE5B2B/archive/` with
   historical labels, and the one still-active cross-reference to the walkthrough script (in
   `RECOVERY_GATE5B2B/09_BROWSER_ACCEPTANCE.md`) was updated to point at the new location.
4. No estate-fee calculator work was started. No staging deployment occurred.

## Result at a glance

| Item | Result |
| --- | --- |
| Server tests | 162/162 passing (139 baseline + 23 new/changed) |
| Server build | 0 errors, 84 pre-existing warnings (unrelated to this gate) |
| RECOVERY_LOCAL client build | 0 errors, 115 pre-existing warnings (unrelated to this gate) |
| Fresh disposable-DB bootstrap | Passed — v1 retired immediately, v2 active, both 28 items |
| Seed idempotence rerun (disposable DB) | Passed — no duplicate rows |
| Rebuild against the live shared recovery DB | Passed — v1's genuine stale wording preserved untouched, v2 created with corrected wording, 2 pre-existing Estate Matters remained linked to v1 unaffected |
| Seed idempotence rerun (live shared DB) | Passed — no duplicate rows |
| Docker six-service health | All six healthy after rebuild |
| Authenticated Will Intake lifecycle smoke | Passed — all 6 history events observed live |
| Authenticated Estate Matter smoke | Passed — new matter selected v2, 28 items, corrected wording |
| Cross-user negative (Will Intake + Estate Matter, 5 endpoints) | All returned 403 |
| External connection scan | No egress outside Docker-internal network |
| Visible interactive browser walkthrough | **Not completed** — browser automation tooling was non-functional in this environment (see `06_BROWSER_ACCEPTANCE.md`); extensive equivalent evidence was instead gathered via authenticated API calls against the live running stack |

## Gate closure

Gate 5B2A and Gate 5B2B are formally closed as of this commit, subject to the one open item in
`11_REMAINING_LIMITATIONS.md` (interactive browser walkthrough still outstanding — a ready-to-run
script is provided for the next session with working browser tooling, or for direct human
execution).

Calculator and staging work were **not** started in this gate, per the non-negotiable rules.
