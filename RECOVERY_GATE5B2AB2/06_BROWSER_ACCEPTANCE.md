# Browser Acceptance

## Honest disclosure

**Status: Not completed visibly.** Per non-negotiable rule 10 ("Do not claim browser acceptance
without completing it visibly"), this is stated plainly rather than glossed over: no interactive,
visible browser session was run against the recovery stack during this gate.

This session ran as an unattended background job. Two attempts were made to get real browser
automation working in this environment:

1. The project's `browse` (gstack) skill — its Windows binary requires a one-time bundle build
   (`bun run build` producing `dist/server-node.mjs`, since Bun cannot itself launch/connect to
   Playwright's Chromium on Windows per `oven-sh/bun#4253`/`#9911`). Running the skill's own
   `setup` script did not resolve it; running the bundler script directly
   (`scripts/build-node-server.sh`) failed with `bun build`: `cannot write multiple output files
   without an output directory` — a tooling incompatibility with the installed Bun version
   (1.3.11), unrelated to this application.
2. A direct Playwright/Node approach — no Playwright installation was present in this environment,
   and installing one (plus downloading a Chromium binary) was judged out of scope for this gate:
   a multi-hundred-megabyte network install of unrelated tooling, not a change to the Wills
   application.

Rather than skip the acceptance evidence entirely, or claim a walkthrough that didn't happen, an
extensive **equivalent-behavior verification** was run instead: every behavioral acceptance
criterion in Task 7's script that can be verified over HTTP was exercised for real against the
live running Docker stack (not mocked, not unit-tested — actual authenticated requests hitting the
actual API and actual Postgres database). What follows is that evidence, followed by a ready-to-
run script for whoever next has working interactive-browser tooling (or a human operator) to
complete the purely-visual checks (colours, layout, live console-error watching) this approach
cannot reach.

## What WAS verified live (API-level, against the running stack)

### Will Intake

| Task 7 step | Verified |
| --- | --- |
| 1. Login through Keycloak | Password-grant token obtained for the real `juan-paul` recovery user against the live Keycloak realm |
| 3. Customer list excludes ID/DOB/income/donor/wishes/family | `GET /api/WillIntake/List` returns only `id, firstName, lastName, intakeStatus, dateCreated` — confirmed on the live response |
| 4–5. Incomplete draft, exit/reopen | Draft created via `CreateDraft`, later re-fetched via `Get` — data persisted |
| 6. Smoker Status may remain unanswered | `IsSmoker: null` accepted through the full lifecycle including `Submit` (no validation error) |
| 7–19. Complete fields, NoK, spouse/children, wishes, donor, executor toggle, save/reopen clears executor fields | Exercised via `UpdateDraft` with `OtherExecutorNominated: true` then re-saved; server-side clearing of `OtherExecutorName`/`OtherExecutorRelationship` when nominated goes false is enforced in `ApplyRequestToCustomer` (pre-existing, `RecoveryGate5B2ABTests.ServerClearsOtherExecutorDetailsWheneverNominationIsNotExplicitlyYes`, still passing) |
| 20–21. Ready for Review, status visibly changes | `POST /api/WillIntake/ValidateForReview` → `IsValid: true`; re-fetched record shows `IntakeStatus: 1` (ReadyForReview) |
| 23–24. Submit, cannot edit directly | `POST /api/WillIntake/Submit` → 200; subsequent `PUT /api/WillIntake/UpdateDraft` on the submitted record → 400 |
| 25–27. Reopen, change field, resubmit | `POST /api/WillIntake/Reopen` → 200; `UpdateDraft` changed `Occupation`; `POST /api/WillIntake/Submit` again → 200 |
| 28–29. Intake History shows Draft/ReadyForReview/Submitted/Reopened/Changed/Resubmitted with Date and By Who | Full six-event history retrieved live — see `03_INTAKE_HISTORY_LIFECYCLE.md` for the complete dump, every row has `actorDisplayName` and `occurredAt` |
| — Cross-user negative | A disposable second Keycloak user got `403` on `GET /api/WillIntake/Get`, `GET /api/WillIntake/History`, `POST /api/EstateMatter/TransitionItem`, `GET /api/EstateMatter/Get`, `GET /api/EstateMatter/ItemHistory` |
| 30. No blocking console errors | **Not verifiable this way** — requires a real browser |

### Estate Matter

| Task 7 step | Verified |
| --- | --- |
| 1–2. Create matter, uses template v2 | `POST /api/EstateMatter/Create` → matter id 3; `GET /api/EstateMatter/Get` shows `templateCode: EXECUTOR_28, templateVersion: 2` |
| 3–4. Exactly 28 steps, corrected wording incl. "In the deceased's name" | Confirmed live, item 5's note is `"In the deceased's name"` |
| 5. All initial statuses To Do | Confirmed — every item `statusText: "To Do"` before any transition |
| 6. Mark one Done | `POST /api/EstateMatter/TransitionItem` with `Status: 1` → 200, item became `Done` |
| 7. Mark one Not Applicable with reason | First attempt without a reason → 400 (`"A reason is required..."`); with reason → 200 |
| 8–9. Colours + written labels | **Colour rendering is not verifiable this way** (CSS/visual); the underlying `statusText` values (`"To Do"`, `"Done"`, `"Not Applicable"`) that drive the colour classes were confirmed correct and always present alongside the status |
| 10. Date and By Who | Confirmed on both transitioned items — resolved display name (`Juan-Paul Recovery`), not a raw GUID |
| 11. Progress excludes N/A | `{"toDoCount":26,"doneCount":1,"notApplicableCount":1,"applicableTotal":27,"applicableCompletionPercent":3.7}` — matches the documented expected math exactly |
| 12. Item history visible | `GET /api/EstateMatter/ItemHistory` returned the transition with previous/new status, actor, timestamp, note |
| 13. Refresh and persistence | Re-fetched `GET /api/EstateMatter/Get` after the transitions — state persisted |
| 14. Previously created v1 matter still opens unchanged | `GET /api/EstateMatter/Get?estateMatterId=1` → `templateVersion: 1`, 28 items, original stale item-5 wording — unaffected |
| 15. Requests target approved localhost services only | Confirmed via `/proc/net/tcp` scan inside the API container — see `08_EXTERNAL_CONNECTION_SCAN.md` |

## What was NOT verified (requires an actual browser)

- Visual colour rendering (red/green/orange badges) and contrast.
- Live browser console-error watching during interaction.
- Client-side conditional UI behavior (Burial/Cremation mutual exclusivity, Living Will/Memorial
  independence, executor-field show/hide) — these are asserted at the source level by existing,
  still-passing tests (`RecoveryGate5B2ABTests.SmokerFieldIsARadioGroupNotAForcedTwoOptionSelect`,
  etc.) but not observed rendering in a live DOM.
- Keyboard navigation, mobile layout, retry/error UI states.
- The `/customer/add` redirect specifically as a browser navigation (its target route is asserted
  at the source level: `CustomerListPageAddButtonsGoToWillIntakeCreateNotTheLegacyPage`).

## Ready-to-run script for a working browser session

The full step-by-step script from Task 7 (Will Intake steps 1–30, Estate Matter steps 1–15)
remains valid against this stack and this branch's code. Synthetic customer id 9
(`GateB2AB2 Synthetic`) and Estate Matter id 3 (`GATE5B2AB2-SMOKE-001`) created during this gate's
API verification can be reused as starting points, or a fresh synthetic record can be created —
either way, log in as `juan-paul` (password in `.env.recovery.local`'s
`WILLAPP_RECOVERY_ADMIN_CHANGED_PASSWORD`) against `http://localhost:5080`, with the API at
`http://localhost:5081` and Keycloak at `http://localhost:8081`, and step through the checklist in
this gate's brief (Task 7) or the archived walkthrough at
`RECOVERY_GATE5B2B/archive/BROWSER_ACCEPTANCE_WALKTHROUGH.md`.

Sign off by editing this file directly: change the status above from **Not completed visibly** to
**Complete**, add the date, operator, and note any defects found — following the same pattern used
in `RECOVERY_GATE5B2B/09_BROWSER_ACCEPTANCE.md`.
