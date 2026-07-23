# 20 — Security and Synthetic Data

## Synthetic data only (boundary #11)

Every piece of test data created or used during this gate was synthetic:

- **Keycloak test user**: `gate5b2c-test-user` / `gate5b2c-test-user@example.local`, created via
  the Keycloak admin API in the shared realm's `elevate-protector` realm for this gate only, and
  **deleted** at the end of the browser-acceptance walkthrough (`19_BROWSER_ACCEPTANCE.md`).
- **Synthetic customer**: `Synthetic Customer`, `synthetic.customer@example.local`, ID number
  `0000000000000`, inserted directly into the disposable `willapp_gate5b2c` Postgres database
  (destroyed with the rest of that database when the isolated Compose stack was torn down).
- **Excel-COM parity scenarios**: all 12 scenarios use synthetic numeric inputs (round numbers,
  clearly fabricated estate values, no real names, no real ID numbers).
- **Disposable Postgres probes**: `wills_gate5b2c_fresh` database on a throwaway container,
  admin account ID `gate5b2c-admin` — removed entirely at the end.

No real customer, estate, or personal data was read, written, or referenced anywhere in this gate.

## No new attack surface beyond the existing pattern

- **Authorization**: `EstateCalculatorController` uses exactly the same `[Authorize]` +
  `IRecordAuthorizationService` pattern as every other controller — no new bypass, no new
  privileged role, no anonymous endpoint.
- **Actor provenance**: `Save`'s `CreatedBy` always comes from `ICurrentUserService.AccountId`
  (resolved from the validated JWT) — `EstateCalculatorSaveRequest` has no client-settable actor
  field of any kind.
- **Output integrity**: `Save` recomputes the output server-side from the input rather than
  persisting a client-supplied output — a tampered client cannot cause an incorrect value to be
  stored (see `09_SNAPSHOT_PERSISTENCE.md`).
- **SQL injection**: the migration script and all EF queries use parameterized queries /
  `ExecuteSqlRawAsync` on a static, non-interpolated script string — no user input is ever
  concatenated into SQL.
- **Mass assignment**: `EstateCalculatorInput` and `EstateCalculatorSaveRequest` are explicit,
  closed DTOs — no `[Bind]`-all or dynamic property binding.

## No production credentials or environments touched (boundary #10)

- No staging environment enabled or referenced.
- No AWS S3 credentials used (`AwsConfiguration__AWSAccessKey`/`SecretKey` left empty, same as the
  existing recovery Compose defaults).
- No production SMTP — `mailpit` (a local SMTP catcher) was the only mail sink involved.
- No identity-manager or historical Postgres/Keycloak instances enabled.
- The Keycloak instance used was the shared **Recovery-environment** instance, not production.

## Legal/tax disclaimer

See `14_LEGAL_DISCLAIMER_BOUNDARY.md` — no legal, financial, or tax advice claim anywhere.
