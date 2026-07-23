# Remaining Limitations

1. **Interactive browser walkthrough not completed.** The `browse` (gstack) skill's Windows
   binary is non-functional in this environment (bundler failure independent of this
   application), and no Playwright installation was available as a fallback. Extensive
   equivalent-behavior verification was run at the API/database level instead (see
   `06_BROWSER_ACCEPTANCE.md`). Purely visual checks (badge colours/contrast, live console-error
   watching, client-side conditional rendering, keyboard navigation, mobile layout) remain
   genuinely unverified and require either a human operator or a session with working browser
   tooling. A ready-to-run script is provided.

2. **Version 1's stale wording is permanent, by design.** Item 5's note on `checklist_template_item`
   for template version 1 will read `"In deceased's name"` forever on this database — that is the
   intended outcome of treating an instantiated template as immutable, not an unresolved defect.
   Any Estate Matter created before this gate (ids 1 and 2 on the live shared stack) will continue
   to display that exact wording. This is now clearly documented rather than silently inconsistent
   with the source catalog.

3. **The `UpdateDraft` history-guard regression** (see `03_INTAKE_HISTORY_LIFECYCLE.md`) was
   introduced and fixed within this same gate, before any commit — it never shipped as a defect.
   It is recorded here for provenance: it is a reminder that any future lifecycle-event addition to
   `CustomerIntakeHistory` should re-check every existing `AnyAsync(h => h.CustomerId == ...)`-
   style guard elsewhere in the controller, since such guards are easy to silently invalidate.

4. **`EstateMatterController`'s template-selection query does not filter on `ApprovalStatus`.**
   It only checks `RetiredAt == null`, then takes the highest `Version` — a template left at
   `ManagementSupplied` (the status version 2 was seeded with, matching version 1's status and the
   gate's own instruction) is selected exactly the same as one marked `LegalReviewed`. This was
   already true before this gate and is unchanged; noting it here since it's adjacent to this
   gate's work and not otherwise documented elsewhere.

5. **Synthetic test data left on the shared recovery database.** Customer id 9 (`GateB2AB2
   Synthetic`) and Estate Matter id 3 (`GATE5B2AB2-SMOKE-001`) were created during live
   verification and intentionally left in place — consistent with how prior gates' smoke-test
   records (customer id 6, matter id 2 `AUDIT-SMOKE-001`) were also left in place — so the
   history/evidence in `03_INTAKE_HISTORY_LIFECYCLE.md` and `06_BROWSER_ACCEPTANCE.md` remains
   inspectable. All synthetic, no real customer data.

6. **Calculator and staging work were not started**, per the non-negotiable rules for this gate.
