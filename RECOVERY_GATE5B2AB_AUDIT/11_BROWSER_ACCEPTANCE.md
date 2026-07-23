# 11 — Browser Acceptance

## Update 2026-07-23

This script was **not** executed interactively through a browser this pass. Instead, the
equivalent facts for the Estate Matter section (exact-28-item count, "To Do" status text) were
confirmed directly against the live API — see `13_COMMANDS_RUN.md` Section C and
`10_TEST_AND_BUILD_RESULTS.md`. One relevant deviation was found: item 5's seeded `note` reads
"In deceased's name" on the live stack, not the corrected "In the deceased's name" — a stale-seed
-data artifact from before the wording fix, not a code defect (see `14_REMAINING_LIMITATIONS.md`).
A browser session against this same stack would show the same stale text until the operator
resets the `postgres-app` volume or ships a new template version.

The cross-user negative checks (item 10 under Will Intake, item 10 under Estate Matter) were
run at the API level instead of via an incognito browser session, using a disposable
Keycloak user created via the master-realm admin API and deleted afterward — both returned 403.

The remaining steps below (multi-tab concurrency conflict, assign-owner authorization, close/
reopen, transition history, organ-donor/executor conditional UI behavior) were **not** exercised
this pass; they still require an actual interactive browser walkthrough.

## Honest disclosure

The audit environment could not launch a browser or the recovery stack. What follows is the
acceptance script for the host operator to execute against a running `docker compose -f
docker-compose.recovery.yml up`.

The previous 5B2B browser-acceptance sign-off (`e34186e docs: record task 12 browser
acceptance sign-off` and `RECOVERY_GATE5B2B/09_BROWSER_ACCEPTANCE.md`) is preserved and this
audit script is additive — it re-runs the critical acceptance path plus the audit-specific
changes (status text, seed wording, guard existence).

## Preconditions

- Recovery stack up and healthy (`docker compose ... ps` shows all services Up).
- Keycloak realm loaded and the recovery admin user's `sub` matches
  `WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID` in `.env` (see the Keycloak `sub` drift note in
  `RECOVERY_GATE5B2B/12_REMAINING_LIMITATIONS.md`).
- Browser: log in as the recovery admin.

## Will Intake acceptance

1. **Nav** — Click "Will Intake" in the top nav. Expected: land on the intake list page
   (`/intake/list`), no console errors. Loading, empty, and populated states render correctly.
2. **Create draft** — Click "Create" → fill only the personal fields (leave `Language`,
   `NextOfKin`, etc. empty) → click Save Draft. Expected: 200, stays on the page, "Draft
   saved" indicator visible; refreshing the page loads the same data back.
3. **Complete mandatory fields** — Fill `Language`, all `NextOfKin` fields, `Wishes` selecting
   `Burial`, both organ-donor toggles, executor nomination toggles. Try `Cremation` — the
   `Burial` selection clears. Try `Living Will` on — `Burial` stays. Try both `Living Will`
   and `Memorial` on — both stay. **Fix confirmed if** the Burial/Cremation radio pair is
   mutually exclusive but Living Will and Memorial are independent checkboxes.
4. **Executor conditional** — Toggle `Other executor nominated` = Yes. Expected: `Other
   Executor Name` and `Other Executor Relationship` fields appear as mandatory. Toggle off:
   fields disappear or become ignored.
5. **Spouse** — Add a spouse with all mandatory fields (Title/Initial/FirstName/LastName/
   ContactNumber/Email/DateOfBirth/IDNumber). Leave `MaidenName` blank. Expected: no
   validation error on `MaidenName`. Save.
6. **Multiple children** — Add three children each with DOB/Title/Initial/Full Names/Surname.
   Leave one with only Initial filled → expect "empty shell" error on submit. Remove the
   incomplete child → submit succeeds.
7. **Draft → Ready for Review → Submit** — Trigger the review action; ensure all mandatory
   fields validate. Submit. Expected: response shows `IntakeStatus = 2`, `SubmittedAt` set,
   `SubmittedBy` = current user id.
8. **Reopen** — Click "Reopen" on the submitted intake. Expected: status returns to `Draft`;
   `UpdatedAt` advances.
9. **Sensitive-data isolation on list** — Return to `/intake/list`. Expected: list shows only
   name, status, date created. No `IDNumber`, `MonthlyIncome`, donor flags.
10. **Cross-user negative** — In an incognito session, log in as a different recovery user
    (create one via Keycloak admin). Try to open the first user's intake URL directly.
    Expected: 403 / Forbidden.

## Estate Matter acceptance

1. **Nav** — Click "Estate Matters" in the top nav. Expected: list page (`/estate/list`),
   loading and empty states render.
2. **Create matter** — From a submitted customer profile (`CustomerProfilePage` after
   Gate 5B2B routing fix `2bf9447`), click "Create Estate Matter". Expected: 200, redirects to
   `/estate/{id}`.
3. **Exactly 28 items** — Verify the detail page displays 28 checklist items in ascending
   sequence 1..28 with the exact prompt-approved wording (see
   `RECOVERY_GATE5B2AB_AUDIT/04` and `05` for the traceable strings). **Fix D1 confirmed if**
   item 5's note reads "In the deceased's name" (not "In deceased's name"), item 21's note
   reads "Complete list of all assets, liabilities and beneficiaries", item 28's note reads
   "Master issues a filing slip and discharge certificate".
4. **Initial status** — Every item shows badge text "To Do" with the red badge class.
   **Fix D2 confirmed if** the badge text is "To Do" (with space), not "ToDo".
5. **Mark Done** — Transition item 1 to Done. Expected: badge turns green with text "Done",
   Date is populated, "By Who" shows the current user's display name (not their raw account
   id, when the account has FirstName/LastName populated).
6. **Mark Not Applicable requires reason** — Click "Mark Not Applicable" on item 17. Leave
   reason blank → confirm. Expected: inline error "A reason is required to mark this step Not
   Applicable." Enter a reason → confirm. Expected: badge turns orange with text "Not
   Applicable", the reason is visible in the item's expanded details.
7. **Progress excludes N/A** — Header shows "Not Applicable: 1", "To Do: 26", "Done: 1", and
   the progress percent reflects `1 / (26 + 1) = 3.7%`. Mark another 25 items N/A. Progress
   for the remaining 1 To Do + 1 Done = 50%. Mark the remaining To Do as N/A. Progress
   shows a neutral (no percentage, e.g. `—`) rather than a divide-by-zero error.
8. **History** — Click the history control on item 1. Expected: chronological list of
   transitions, each with previous → new status (using approved labels), actor name,
   timestamp, and any note. **Fix D2 confirmed if** the status texts in history are "To Do"
   and "Done", not "ToDo" and "Done".
9. **Concurrency conflict** — Open item 1 in two tabs. Update the item in tab 1. In tab 2,
   without refreshing, attempt to change status. Expected: 409 with "This checklist item was
   modified by another request. Reload and try again." Refresh tab 2 → update succeeds.
10. **Cross-user negative** — As a second recovery user (unrelated to the matter), try to
    open the matter URL. Expected: 403.
11. **Assign owner** — As a `ManageAll` user, click Assign → pick another user. Expected: 200,
    list shows the new assigned owner. As a non-`ManageAll` user, expect 403.
12. **Close and reopen** — Close the matter → status = Closed, ClosedDate set. Reopen →
    status = Open, ClosedDate cleared.

## What must not be tested here

- Do not run the estate-fee calculator: it is deliberately not implemented in this gate.
- Do not use real customer, will, family, or estate data.
- Do not test against production Keycloak or historical PostgreSQL — see the boundaries in
  the audit prompt.
