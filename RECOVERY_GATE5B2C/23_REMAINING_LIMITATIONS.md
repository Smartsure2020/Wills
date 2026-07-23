# 23 — Remaining Limitations

Honest accounting of what this gate did not fully cover, so a future session (or a human
reviewer) knows exactly where to look before relying on this work.

## 1. No interactive, click-driven browser walkthrough

This session has no browser-automation tool available. The full authenticated API round trip
(the actual business logic) and the deployment wiring (frontend serves the compiled client
assembly, both routes return 200) were verified with real HTTP requests against a real Keycloak
JWT and a real Postgres database — see `19_BROWSER_ACCEPTANCE.md`. What was **not** visually
confirmed: the 14-section form actually renders with correct labels, the results panel groups and
formats values as intended, the "Unlimited → literal text" and "Medical Aid note" UI-only
behaviours actually appear on screen, and the Save button's success/error states display
correctly. These are all implemented and code-reviewed (`12_BLAZOR_UI.md`) and the client builds
with 0 errors, but a human should do one real click-through before shipping to real users.

## 2. Excel-COM parity harness covers representative scenarios, not exhaustive enumeration

12 scenarios / 648 cell comparisons were chosen to hit every band, boundary, and quirk called out
in the handoff bundle, but they are not an exhaustive sweep of the input space (e.g., not every
possible combination of all 40 inputs simultaneously). The 50 unit tests fill some of this gap
with pure boundary-value analysis (particularly master fee and conveyancing), but a future gate
could extend the Excel-COM scenario set further if a specific untested combination becomes a
concern.

## 3. One documented, non-defect floating-point artifact

`J6` for the synthetic "Unlimited" plan differs from Excel by ~R925,378 due to IEEE-754 double
precision limits in Excel's own storage of the `9E+21` literal — see `16_PARITY_RESULTS.md` for
the full root-cause analysis. This is not a defect and was not "fixed" by expanding the tolerance
list, per the gate's preserve-don't-fix philosophy — but it is a real difference between what
Excel shows and what a mathematically-exact decimal engine computes, worth knowing about if the
Unlimited plan is ever exercised in a support/QA conversation.

## 4. No CI wiring

This gate did not add the new test project(s) or the parity CLI to any CI pipeline definition —
none was found in the repository to extend. The tests run correctly via `dotnet test` locally;
wiring them into automated CI (if one is introduced later) is out of scope here.

## 5. Ruleset seed is V1 only

Only one ruleset version (`ESTATE_FEE_V1`) exists. The versioning/retirement mechanism
(`07_RULESET_VERSIONING_AND_SEEDING.md`) is built and tested structurally
(idempotent seed, immutability guard) but has not been exercised with a real V2 — there is no
second workbook to seed from yet.

## 6. No saved-calculations list page

`GET /api/EstateCalculator/List` exists and is verified working (`19_BROWSER_ACCEPTANCE.md`), but
there is no dedicated Blazor page consuming it yet — a deliberate scope reduction from the
handoff bundle's suggested `EstateCalculatorSavedListPage.razor` (see `04_ENGINE_ARCHITECTURE.md`
§ Deviations). A future gate could add this UI without any server-side changes.

## What is NOT a limitation (confirmed complete)

- Server-side calculation correctness — 50 targeted unit tests + 647/648 Excel-COM comparisons
  (the 1 non-match is understood and explained, not unexplained).
- Database migration — verified against a real, disposable Postgres, including idempotency.
- Authorization — verified live against a real Keycloak JWT, including the negative paths (401,
  403, 400).
- Baseline preservation — all 162 pre-existing tests still pass.
- Workbook integrity — SHA-256 unchanged before and after every extraction/parity run; workbook
  never committed.
