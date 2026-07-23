> **HISTORICAL PLANNING DOCUMENT.** This is the walkthrough script actually used to produce the
> Task 12 sign-off recorded in `../09_BROWSER_ACCEPTANCE.md` ("Scenario source" reference,
> completed 2026-07-23). Archived here after the fact — the checklist wording it references
> (e.g. item 5's note) reflects the version-1 template and predates the version-2 wording
> correction done under Gate 5B2AB.2. Kept for provenance; see
> `../../RECOVERY_GATE5B2AB2/06_BROWSER_ACCEPTANCE.md` for the current closure walkthrough.

# Gate 5B2B — Browser Acceptance Walkthrough

Task 12 from the gate brief, expanded into a step-by-step scenario with expected outcomes and what to check. Run against the local Docker stack. **Synthetic data only.**

---

## Preconditions

Before you start:

1. All 6 Docker containers healthy:
   ```powershell
   docker compose -f docker-compose.recovery.yml ps
   ```
   All should show `healthy` (or `running` for stateless ones). If not: `docker compose -f docker-compose.recovery.yml up -d --build` and wait.

2. You have a working local realm user credential. If you don't:
   - Open Keycloak admin at http://localhost:8081 (master admin).
   - In the app realm, create or reset a synthetic user (e.g. `test.executor@example.local` / `Test1234!`).
   - Assign whatever role your app uses for "can access a customer" (check `07_LEGAL_REVIEW_BOUNDARY.md` or the auth code if unsure).

3. At least one **synthetic submitted Customer** exists in the app database. If not, create one through the Customer intake flow (Gate 5B2A) before starting this walkthrough.

4. Open a fresh browser (or Incognito) and DevTools with the Network and Console tabs visible. Leave DevTools open throughout.

---

## Step 1 — Login

**Action:** Go to `http://localhost:3000` (or whatever your frontend port is). Log in as the synthetic user.

**Expected:**
- Redirect to Keycloak, then back with a session.
- No console errors (yellow warnings are fine).
- Network tab: only requests to `localhost` origins.

**Check:** ☐

---

## Step 2 — Open a synthetic submitted customer

**Action:** Navigate to the Customer list. Open one that's in `Submitted` status.

**Expected:**
- Customer detail page loads.
- Estate Matter section is visible (either a list, an empty state, or a "Create Estate Matter" button).

**Check:** ☐

---

## Step 3 — Create an Estate Matter

**Action:** Click "Create Estate Matter" (or equivalent). Confirm any confirmation prompt.

**Expected:**
- Redirect to the new Matter detail page, or the Matter appears inline.
- One API call to `POST /api/estatematters` returning 201.
- Response body includes `matterReference`, `status`, `openedDate`, and a `checklistInstance` block.

**Check:** ☐

---

## Step 4 — Verify exactly 28 ordered steps

**Action:** Scroll through the checklist on the Matter detail page.

**Expected:**
- Exactly 28 rows/cards, numbered 1 through 28 in order.
- No missing numbers, no duplicates.
- Row 1 title starts with "Obtain".
- Row 28 title starts with "Apply".

**Sanity check via DevTools:** the JSON response to `GET /api/estatematters/{id}` should have exactly 28 items in the checklist array.

**Check:** ☐

---

## Step 5 — Verify all initial statuses are To Do

**Action:** Look at the status column/badge on every row.

**Expected:**
- Every row shows "To Do" (written).
- Every row shows the **red** colour for To Do.
- No row shows Done, N/A, or blank.

**Check:** ☐

---

## Step 6 — Mark one item Done

**Action:** Pick a row (e.g. row 1). Change its status to **Done**. Optionally set an effective date and add a note. Save.

**Expected:**
- Row updates to "Done" (written) with **green** colour.
- `By Who` displays your logged-in user's display name.
- `Date` displays the effective date you chose (or today if defaulted).
- One API call: `PATCH /api/checklist-items/{id}` returning 200.
- No console errors.

**Check:** ☐

---

## Step 7 — Mark one item Not Applicable with a required reason

**Action:** Pick a different row (e.g. row 17 — SAPS criminal-record check). Change its status to **Not Applicable** without entering a reason first, and try to save.

**Expected:**
- Save is blocked with a validation message like "N/A reason is required".
- No PATCH is fired (or fires and returns 400).

**Then:** enter a reason (e.g. "Deceased had no criminal record on file — verified by family"). Save.

**Expected:**
- Row updates to "Not Applicable" (written) with **orange** colour.
- N/A reason is visible on the row (or in an expandable panel).
- `By Who` and `Date` populate as in step 6.

**Check:** ☐

---

## Step 8 — Confirm Date and By Who display

**Action:** Look at rows 1 (Done) and 17 (N/A).

**Expected:**
- Both show a resolved display name in `By Who`, not a raw GUID.
- Both show a date in a human-readable format.
- Row 5 (still To Do) shows Date and By Who as blank or "—" (not "unknown user" or a broken value).

**Check:** ☐

---

## Step 9 — Confirm colours

**Action:** Look at the checklist as a whole.

**Expected:**
- Row 1 (Done): **green** background/badge.
- Row 17 (N/A): **orange** background/badge.
- Every other row (To Do): **red** background/badge.
- The written status text is legible on every colour — not white-on-white, not low-contrast.

**Accessibility check:** with DevTools, temporarily add `filter: grayscale(100%)` to the checklist container. You should still be able to tell status from the written text alone.

**Check:** ☐

---

## Step 10 — Confirm written status remains visible

**Action:** Same view as step 9.

**Expected:**
- The word "Done", "To Do", or "Not Applicable" appears on every row regardless of colour.
- No row communicates status through colour only.

**Check:** ☐

---

## Step 11 — Verify progress recalculates correctly

**Action:** Look at the summary header on the Matter detail page.

**Expected:**
- Counts: To Do = 26, Done = 1, Not Applicable = 1.
- Applicable total = 27 (To Do + Done, excludes N/A).
- Percentage = 1/27 ≈ **3.7%** (or your UI's rounding).
- N/A is not counted as incomplete and is not counted as complete.

**Check:** ☐

---

## Step 12 — Open item history

**Action:** Open the history/audit view for row 1 (the one you marked Done).

**Expected:**
- At least one history entry: `previous = ToDo`, `new = Done`, actor = your user, timestamp = when you clicked save.
- No entries with a blank actor.
- History cannot be edited or deleted from the UI (no edit/delete buttons).

**Check:** ☐

---

## Step 13 — Reload and confirm persistence

**Action:** Hard reload the browser (Ctrl+Shift+R). If prompted to log in again, do so.

**Expected:**
- The Matter reopens with the same 28 rows in the same state.
- Row 1 still Done (green), row 17 still N/A (orange) with the reason preserved.
- Progress header still shows 1/27 ≈ 3.7%.
- History for row 1 still shows the entry from step 12.

**Check:** ☐

---

## Step 14 — Attempt unauthorized access with another user

**Action:**
- Note the URL of the Matter detail page — it will contain the Matter ID, e.g. `/estate-matters/abc-123`.
- Log out. Log in as a **different** synthetic user who does **not** own the underlying Customer. Create the second user in Keycloak if you don't have one.
- Paste the Matter URL directly into the browser.

**Expected:**
- A 403 or 404 response, or a "you don't have access to this Matter" UI state.
- Not a partial render, not a stack trace, not the actual Matter data.

**Bonus:** try `PATCH /api/checklist-items/{itemIdFromOtherUsersMatter}` directly via DevTools with `fetch()`. Expected: 403/404.

**Check:** ☐

---

## Step 15 — Confirm no blocking console errors

**Action:** Scroll back through the DevTools Console for the whole session.

**Expected:**
- No red errors that block functionality.
- Yellow warnings are fine to note but not to block acceptance.
- If you see red errors, capture a screenshot before deciding.

**Check:** ☐

---

## Step 16 — Confirm requests remain within approved local endpoints

**Action:** In DevTools Network tab, filter by `Domains` (or sort by domain).

**Expected:**
- Every request goes to `localhost` (or the Docker network hostname if you're inside the container network).
- Zero requests to any external host (no `*.amazonaws.com`, no `*.googleapis.com`, no telemetry).
- If Keycloak is running on a subdomain, that's fine — but it should still be a local host.

**Check:** ☐

---

## Sign-off

Once every box above is ticked:

1. Update `09_BROWSER_ACCEPTANCE.md`:
   - Change status from **Partial** to **Complete**.
   - Add today's date and your name.
   - Note the synthetic user IDs used (not passwords).
   - Attach at least one screenshot showing all three colours on the checklist.
2. Return to `HUMAN_REVIEW_CHECKLIST.md` and tick the section 11 boxes.
3. Proceed to the accept-or-return decision in section 12 of the review checklist.

**If any box above cannot be ticked:** stop the walkthrough. Record which step failed and what you saw. That becomes a specific return comment on Gate 5B2B — do not accept.

---

*Synthetic data only. Do not use real customer names, real ID numbers, real death certificates, or real wills in this walkthrough — even for testing.*
