# Gate 5B2B — Human Acceptance Review Checklist

Tick through this before accepting `fee573e` on `recovery/gate-5b2b-estate-executor-workflow`.

**Rule:** any unchecked box → send back with a specific comment, not a general "please fix".

---

## 1. Gate discipline

- [ ] Branch is `recovery/gate-5b2b-estate-executor-workflow`, forked from the accepted 5B2A commit `fde7846`.
- [ ] Only one new commit on the branch: `fee573e — feat: implement estate executor workflow`.
- [ ] `GATE_5B2B_BRIEF.md` in the repo root is untracked (correct — it's the input brief, not a deliverable).
- [ ] `RECOVERY_GATE5B2B/` contains all 13 required docs (`00_` through `12_`). Spot-check that `10_FILES_CHANGED.md` matches `git show --stat fee573e`.

## 2. Non-negotiables the gate explicitly forbids

- [ ] No estate-fee calculator anywhere (grep the diff for `fee`, `percentage`, `calculate`, `3.5`, `Fee` — should only appear as inert note text).
- [ ] No statutory-deadline calculation (grep for `AddDays`, `DueDate`, `Deadline` in the new server code — none in transition/instantiation logic).
- [ ] No production S3 / real email / real identity wiring.
- [ ] No historical estate-data migration (i.e. no code that scans old Customers and creates Matters for them).
- [ ] Migration is **additive only** — open `Migration_Gate5B2B.sql` and confirm zero `DROP`, `ALTER ... DROP COLUMN`, or destructive rewrites.

## 3. Data model integrity

- [ ] EstateMatter has: customer FK, matter reference, status, opened/closed dates, assigned owner, created/updated metadata, `RowVersion`.
- [ ] `ChecklistTemplate` has a stable code, explicit `Version`, and is immutable after use — verify the code enforces this, not just the doc.
- [ ] `ChecklistInstanceItem` has `RowVersion` (concurrency), `ActorAccountId` (not display text), `StatusDate`, `AssignedUserId`, `Notes`, `NAReason`, `CompletedAt`.
- [ ] `ChecklistItemHistory` is append-only — search the codebase for `_history.Remove` / `Update(history)` / any UPDATE against the history table. Should be zero.

## 4. 28-step template — verify against the *actual* database, not a test

Run against the local Postgres app database:

```sql
SELECT sequence_number, action_verb, title
FROM checklist_template_items ti
JOIN checklist_templates t ON t.id = ti.template_id
WHERE t.code = 'EXECUTOR_28' AND t.version = 1
ORDER BY sequence_number;
```

- [ ] Exactly 28 rows.
- [ ] Sequence numbers are 1..28 with no gaps or duplicates.
- [ ] Row 7 note mentions "J94" and "14 days".
- [ ] Row 16 note mentions "Section 29" and "30 days".
- [ ] Row 22 note mentions "15 days".
- [ ] Row 23 note mentions "Section 35" and "21 days".
- [ ] Row 26 note mentions "3.5%" and "6%".
- [ ] `LegalReviewStatus` on rows 7, 11, 16, 22, 23, 26 = `ManagementSuppliedUnverified` (or equivalent enum value).

Then re-run seed idempotency check:

```powershell
docker compose -f docker-compose.recovery.yml restart api
# wait for healthy, then re-run the SELECT above
```

- [ ] Row count unchanged (28), no duplicates, no mutation of existing rows.

## 5. Status behavior

- [ ] Initial status of every new instance item = `ToDo`.
- [ ] Enum has exactly three values: `ToDo`, `Done`, `NotApplicable`. **No `InProgress`.**
- [ ] Transitioning to `NotApplicable` without a reason returns a validation error (400), not a 500 or a silent success.
- [ ] Transitioning to `Done` sets `CompletedAt`; transitioning away from `Done` clears it.
- [ ] Every transition inserts one history row inside the same transaction as the item update (open a transition endpoint and read the code — should be one `SaveChangesAsync` covering both).

## 6. Actor identity — this is the critical security check

- [ ] Grep the transition controller/handler for `ActorAccountId`. It must come from `HttpContext.User` / current claims, **never** from the request body/DTO.
- [ ] `ChecklistItemHistory.ActorAccountId` is a FK/GUID, not a string of the display name.
- [ ] The DTO returned to the UI resolves the display name at read time — verify by looking for a `_userDisplayNameResolver` (or equivalent) call in the read path, not the write path.

## 7. Progress calculation

- [ ] Formula: `applicable = ToDo + Done`, `percent = Done / applicable`.
- [ ] Case: all items `NotApplicable` → API returns a neutral value (null / "N/A"), **not** 0/0, not a crash.
- [ ] N/A count is exposed alongside percentage, not hidden.

## 8. Authorization

- [ ] `CanAccessEstateMatterAsync` and `CanAccessChecklistItemAsync` walk item → instance → matter → customer.
- [ ] `AssignOwner` requires the `ManageAll` role — grep the endpoint for the policy/attribute.
- [ ] Direct checklist-item ID substitution is denied: try `GET /api/estatematters/{otherUsersMatterId}` and `PATCH /api/checklist-items/{otherUsersItemId}` as a user who owns a different Matter — both should be 403/404.
- [ ] History endpoints are read-only; no PUT/PATCH/DELETE routes exist for history rows.

## 9. Legal-review boundary

- [ ] The API returns a persistent disclaimer field on Matter/instance responses (grep for "management-supplied", "not independently verified", or similar).
- [ ] The UI renders the disclaimer visibly on the Estate Matter detail page, not just a tooltip.
- [ ] The 14/30/15/21-day figures and R1,000/R250,000/3.5%/6% figures appear only as note text, never in a `DateTime` calculation or a `decimal` fee expression.

## 10. Tests, build, Docker

- [ ] 114/114 tests pass locally on your machine (not just Claude Code's claim — re-run once).
- [ ] The "23→30 table count" regression bump is legitimate and documented in `08_TEST_RESULTS.md`.
- [ ] Server build: 0 errors. New warnings (10) all match the existing CS8618 nav-property pattern.
- [ ] `docker compose -f docker-compose.recovery.yml ps` shows all 6 containers healthy after a fresh `--build`.

## 11. Browser acceptance (Task 12)

- [x] Complete `BROWSER_ACCEPTANCE_WALKTHROUGH.md` in one sitting. **Done by Obi-Juan, 2026-07-23 — all 16 steps executed in order and passed. Sign-off captured in chat and recorded in 09_BROWSER_ACCEPTANCE.md.**
- [ ] Attach a screenshot of the checklist detail page showing all three colours (orange N/A, red ToDo, green Done) side by side to `09_BROWSER_ACCEPTANCE.md`. *(Optional — walkthrough sign-off in the chat log stands in for it; add later if you want a visual artifact.)*
- [x] Update `09_BROWSER_ACCEPTANCE.md` from "Partial" → "Complete" with a signed-off date, or explicitly record which steps remain blocked and why. **Done — status now Complete, dated 2026-07-23.**

## 12. Decision

- [ ] **Accept:** every box above is ticked. Merge into main (or your recovery baseline) and tag.
- [ ] **Return with changes:** at least one box unchecked. Write one line per unchecked item in a return comment; do not restate the whole gate.

---

*This checklist is a review artifact for Gate 5B2B specifically. Do not copy it forward to future gates without adapting it — later gates will have different non-negotiables.*
