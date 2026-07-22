# Gate 5B2B -- Executor Checklist UI

## Pages

- `EstateMatterListPage.razor(.cs)` (`/estate/list`) -- matter reference, customer, owner,
  status, progress, opened date, last movement, plus an inline "Open a new Estate Matter" form
  (Customer Id + optional matter reference) that surfaces the duplicate-open-matter conflict
  from the API with an explicit "Create another anyway" confirmation rather than silently
  retrying.
- `EstateMatterDetailPage.razor(.cs)` (`/estate/detail/{EstateMatterId:int}`) -- summary header,
  a link back to the customer, assigned owner, checklist progress, a status filter (All/To
  Do/Done/Not Applicable), a persistent legal-review disclaimer banner
  (`estate-legal-disclaimer`), and the ordered 28-step checklist.

## Checklist row contents

Each row (`estate-checklist-row`) shows: step number, action + title, explanatory note, status
text **and** colour together (`checklist-status` + one of `-todo`/`-done`/`-na` -- the written
status word is always rendered, never colour alone), Date, By Who (resolved display name), N/A
reason (when applicable), notes, an assigned-user field, and a "View history"/"Hide history"
toggle that lazy-loads the item's audit trail into an inline panel.

## Colours (contrast-checked against the existing light-theme palette in `intake.css`)

- Not Applicable: `#ffedd5` background / `#9a3412` text (orange)
- To Do: `#fee2e2` background / `#991b1b` text (red)
- Done: `#dcfce7` background / `#166534` text (green)

All three exceed WCAG AA contrast for the badge's font size/weight, matching the existing
`status-badge-*` classes' contrast ratios already used for Will Intake statuses.

## Interaction / safety behaviour (TASK 7)

- **Confirmation before data-clearing changes**: reopening an item back to `ToDo` from `Done` or
  `NotApplicable` shows an inline confirmation ("This clears the completion / Not Applicable
  details... Continue?") before submitting, because that transition clears `CompletedAt` /
  `NotApplicableReason`. Marking `NotApplicable` requires typing a reason and pressing an
  explicit "Confirm" button.
- **Safe saving state / no duplicate submissions**: each row tracks its own `IsSaving` flag
  (`ChecklistItemRowState`); action buttons on a row disable themselves while that row's request
  is in flight, preventing a double submit on the same item.
- **Retry/error states**: a failed transition or load shows an inline error banner with a way to
  retry (row-level error text, or a page-level "Retry" button on load failure).
- **Keyboard navigation**: all controls are native `<button>`, `<input>`, `<textarea>`, `<select>`
  elements with associated `<label>`s -- no custom non-focusable widgets.
- **Readable mobile layout**: `estate.css` includes a `max-width: 640px` breakpoint that stacks
  the row header and widens action buttons to full width.

## Design tokens reused

`estate.css` reuses `intake.css`'s existing colour/spacing language (`form-card`,
`submit-action`, `secondary-action`, `submit-error-banner`, `empty-family-state`, `detail-grid`)
rather than introducing a parallel design system, and is linked from `index.html` alongside
`intake.css`.

## Navigation

`INavigatorService`/`NavigatorService` gain `GoToEstateMatterList()` /
`GoToEstateMatterDetail(id)`; `NavMenu.razor` gets an "Estate Matters" link to `/estate/list`.
