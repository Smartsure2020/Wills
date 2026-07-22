# Gate 5B2A -- Client UX

## Pages

### WillIntakeListPage

- Displays all intake records accessible to the current user
- Status badges: Draft (grey), ReadyForReview (amber), Submitted (green)
- Row click routes to WillIntakeDetailPage (if Submitted) or WillIntakePage (if Draft/ReadyForReview)

### WillIntakePage (Intake Wizard)

8-section wizard with section-level progress indicators:

1. **Personal Details** -- Title, Initial, FirstName, LastName, MaidenName, IDNumber, DateOfBirth, ContactNumber, Email, Country, Language
2. **Other Details** -- MaritalStatus, additional fields
3. **Next of Kin** -- FirstName, LastName, ContactNumber, Relationship
4. **Family** -- Optional spouse (single), repeatable children list (add/remove)
5. **Wishes** -- Burial/Cremation (exclusive radio), LivingWill, MemorialPreference
6. **Organ Donation** -- RegisteredDonor, WillDonate (explicit yes/no selection)
7. **Executor Nomination** -- ElevateExecutorNominated toggle, conditional OtherExecutor fields
8. **Review & Submit** -- Read-only summary of all sections, validation error display, Submit button

Features:
- Save Draft available at any point
- Section progress tracked visually
- Validation errors displayed inline and on Review section

### WillIntakeDetailPage

- Read-only view of a Submitted intake record
- ID numbers masked for display
- Reopen button to transition back to Draft

## Service Layer

- `IWillIntakeRestService` registered with Refit for typed HTTP client
- `NavigatorService` extended with 4 will-intake routes: List, Create, Edit, Detail
