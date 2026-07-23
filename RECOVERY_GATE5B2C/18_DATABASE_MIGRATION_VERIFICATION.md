# 18 — Database Migration Verification

Followed the same disposable-Postgres-probe discipline established in
`RECOVERY_GATE5B2AB_AUDIT/13_COMMANDS_RUN.md` § B.5 — a scratch Postgres 16 container, never the
shared/committed database.

## Fresh bootstrap

```
docker run --rm -d --name wills-gate5b2c-pg -e POSTGRES_PASSWORD=gate5b2c -p 55557:5432 postgres:16

$env:WILLAPP_DB_CONNECTION = "Host=localhost;Port=55557;Database=wills_gate5b2c_fresh;Username=postgres;Password=gate5b2c"
$env:ASPNETCORE_ENVIRONMENT = "Recovery"
$env:WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID = "gate5b2c-admin"
$env:WILLAPP_RECOVERY_DEMO_LOOKUPS = "true"
$env:ASPNETCORE_URLS = "http://localhost:5099"
Start-Process dotnet -ArgumentList "Will-Server-master/WillApp.Server/bin/Debug/net8.0/WillApp.Server.dll" ...
Invoke-WebRequest http://localhost:5099/readyz -UseBasicParsing   # 200
```

**Result**: `/readyz` → 200. No exceptions in stderr.

## Seeded ruleset verified via `psql`

```
SELECT code, version, workbook_sha256, trust_admin_fee_percent, trust_discount_rate FROM estate_calculator_ruleset;
```
```
     code      | version |                         workbook_sha256                          | trust_admin_fee_percent |  trust_discount_rate
---------------+---------+------------------------------------------------------------------+-------------------------+-----------------------
 ESTATE_FEE_V1 |       1 | daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df |                  0.8200 | -0.021143604168843876
```

- `estate_calculator_ruleset_tariff` — 30 rows
- `estate_calculator_ruleset_plan` — 8 rows, `EOP_CLASSIC` tariff confirmed `107724.00000000` (not `107726`)
- `estate_calculator_ruleset_conveyance_band` — 5 rows
- Plan table spot-checked: `plan_code=7` (Unlimited) → `mib = 9000000000000000000000.00` exactly

Every value matches `EstateCalculatorRulesetV1Catalog.cs` bit-for-bit — the trust discount rate's
full 18-digit precision survived the round trip through `numeric(19,18)`.

## Idempotent re-run (proves the seed guard works)

Killed the first probe process, restarted the **same** DLL against the **same** database:

```
$env:ASPNETCORE_URLS = "http://localhost:5098"
Start-Process dotnet -ArgumentList "Will-Server-master/WillApp.Server/bin/Debug/net8.0/WillApp.Server.dll" ...
Invoke-WebRequest http://localhost:5098/readyz -UseBasicParsing   # 200
```

**Result**: `/readyz` → 200 again, stderr log empty (no exceptions).

```
SELECT COUNT(*) FROM estate_calculator_ruleset;         -- 1  (unchanged)
SELECT COUNT(*) FROM estate_calculator_ruleset_tariff;   -- 30 (unchanged)
SELECT COUNT(*) FROM estate_calculation_snapshot;        -- 0
```

No duplicate rows, no errors — the `(Code, Version)` guard in
`SeedEstateCalculatorRulesetV1Async` is idempotent, matching the pattern already proven by the
checklist template seeds.

## Cleanup

```
docker rm -f wills-gate5b2c-pg
```

Disposable container removed; no artifact left behind beyond the gitignored
`RECOVERY_GATE5B2C/_run/bootstrap-*.log` files.
