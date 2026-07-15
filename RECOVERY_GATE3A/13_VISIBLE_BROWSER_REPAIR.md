# Visible Browser Repair

Final manual proof supplied by the human:

- `http://localhost:5080` opens.
- Authentication redirects through the local `elevate-protector` Keycloak realm.
- Local `juan-paul` application administrator login succeeds.
- Authenticated application shell renders.
- Top navigation is visible: Customers, Users, Calculator, Templates, Flows, Executor.
- Customers shows a completed fresh-database empty state.
- Users page loads the seeded local account:
  - Name: `Juan-Paul Recovery`
  - Email: `juan-paul@recovery.local`
  - Account type: `Administrator`
  - Manage all: `Yes`
- Calculator loads without an indefinite spinner.
- Templates, Flows, and Executor show completed fresh-database empty states.
- Keycloak master administration console is accessible using `recovery-admin`.

Root cause of persistent loaders:

- The shared `LoadingPanel` always rendered into the DOM and relied on `show`/`hide` classes.
- Multiple pages rendered their own loading panel while the layout also rendered one, all reading the same static `LoadingHandler.IsLoading`.
- Several pages swallowed exceptions and had no explicit loaded/error/empty state, so a fresh empty database did not clearly settle.

Changes made:

- `LoadingPanel` now renders only when `IsLoading` is true.
- Customers, Users, Templates, Flows, and Executor track loaded/error state.
- Empty fresh-database pages now show explicit empty states.
- Failed page loads now show recovery-friendly error text instead of leaving an ambiguous page.
- Flow filter/search/reset paths now clear loading in `finally` blocks.
- External CDN/font links were removed from the recovery frontend entry point.

Page results:

- Users: API returns 1 account, the seeded `juan-paul@recovery.local` administrator.
- Customers: API returns HTTP 200 with 0 customers; UI shows a fresh-database empty state.
- Templates: API returns HTTP 200 with 0 template folders; UI shows a fresh-database empty state.
- Flows: API returns HTTP 200 with 0 open flows; UI shows a fresh-database empty state.
- Executor: API returns HTTP 200 with 0 executor flows; UI shows a fresh-database empty state.
- Calculator: no customer is selected in the fresh database; UI explains the blank rows are working inputs, not recovered lookup data.

Calculator lookup decision:

- Chosen path: B. Do not seed lookup values.
- `Type a name...` is an input placeholder in `Calculator.razor`, not lookup data returned from the API.
- The fresh recovery database has 0 rows in `calculation_item` and `calculation_item_type`.
- The component creates blank working rows from source-defined calculation type ids 1 through 4. No business values were invented.

Validation:

- Recovery tests: 10 passed.
- Server build: passed.
- Client `RECOVERY_LOCAL` build: passed.
- Frontend Docker image rebuilt normally from committed source.
- Recreated frontend container uses the rebuilt image.
- Manual copy into the running frontend container is no longer required.
- Page API probes: all tested page endpoints returned HTTP 200.
- Runtime historical-service log scan: 0 matches.
- Browser boot network smoke: no external requests observed.

Remaining limitation:

- The recovery database is intentionally fresh. Historical business data has not been recovered in Gate 3A.
- Identity-manager, AWS S3, and production email remain disabled.
- Package advisories are deferred outside Gate 3A.
