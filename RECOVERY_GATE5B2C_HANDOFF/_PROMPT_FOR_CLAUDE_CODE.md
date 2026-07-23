# Prompt for Claude Code (PowerShell) — Gate 5B2C

Paste everything below the horizontal rule as your first message to Claude Code.

---

You are executing Gate 5B2C — Estate Fees Calculator Exact Workbook Parity — for the Elevate
Protector Wills application.

A prior static-analysis pass in a separate (Cowork) session prepared a complete handoff bundle
under `C:\Users\renault\Documents\AI\WILLAPP\RECOVERY_GATE5B2C_HANDOFF\`. **Read every file in
that folder before doing anything else.** The bundle is authoritative for workbook analysis so
you don't have to re-derive it:

- `00_HANDOFF_README.md` — orientation, class counts, what Cowork did/did not do.
- `01_WORKBOOK_FINGERPRINT.md` — SHA-256, sheet visibility, named ranges, validations. Recompute
  the SHA against the external authoritative workbook before you trust the bundle; if it does not
  match `daf27c4b2ea2c6671b527fc04e595dab606da040be78f831feec5500467ff8df`, stop and re-extract.
- `02_FORMULA_MANIFEST_134.md` — every one of the 134 formulas classified (56 visible outputs,
  9 hidden deps of visible, 62 hidden alternatives, 4 helper/test/orphan, 3 helper-error/test).
  The residual `_manifest_body.md` in the same folder is a duplicate the sandbox couldn't
  delete — remove it.
- `03_VISIBLE_CALCULATION_PATH.md` — dependency graph rooted at each visible output plus the
  seven critical parity decisions (Trust `Data!I53` not D52/Sheet1!F1, negative discount rate
  `-0.021143604168843876` verbatim, EOP Classic `Data!D54=107724` not the adjacent E54=107726,
  Medical Aid H44 calculated but excluded from H63 and J17, Master fee two-band structure with
  R7,000 cap on the high band only, Feeplan Classic MIB = live `J5*90%`, Estate Duty and CGT
  manual). Treat this file as the arbiter for every "which formula wins" question.
- `04_INPUT_OUTPUT_CONTRACT.md` — every visible input cell → request DTO, every visible output
  cell → response DTO. Use 1:1.
- `05_QUIRKS_AND_HAZARDS.md` — 17 workbook quirks the engine must preserve rather than "fix":
  Medical Aid omission, three trust formulas (two decoy), negative discount rate,
  `Unlimited=9e21` decimal-representable but multiplication-hazardous, `E14`/`E16` alias,
  two mathematically identical Total Disbursements formulas, `E52`/`H52` bond mirror chain,
  blank vs zero semantics, `Data!F77:K78` `#DIV/0!` helpers, ILB column-skip in the plan
  VLOOKUP, etc.
- `06_SUGGESTED_IMPLEMENTATION_MAP.md` — recommended C# namespace layout, full input/output DTO
  skeletons, the one `double` boundary (`ExcelPv.cs`), formula-to-method spot-check with
  workbook-cell comments, PostgreSQL schema outline for ruleset + snapshot, and the test
  surface aligned with the gate prompt. Non-binding — deviate where you have a better idea, but
  document the deviation.

## What the Cowork session already did

- Verified the workbook fingerprint against the expected 134-formula / 3-sheet / 3-named-range
  structure. All match.
- Classified every formula.
- Answered the seven parity questions in `03`.
- **Did not** cut the branch, write engine code, write migrations, write tests, write UI, run
  builds, run tests, drive Excel COM, run Docker, or commit. All of that is yours.

## Non-negotiable boundaries (from the original Gate 5B2C prompt)

1. Stay on .NET 8. Blazor WASM + ASP.NET Core Web API + EF Core + PostgreSQL + Keycloak.
2. Do not introduce a second ORM, second identity system, or replacement frontend framework.
3. Do not modify or commit the management workbook. Excel COM harness must operate on a temp
   copy and delete it afterward.
4. Server-side authoritative calculator. Client is presentation only.
5. `decimal` for persisted money. `double` isolated to `ExcelPv.cs` only; explicit conversion
   at entry and exit, plus workbook-parity rounding.
6. Preserve all 162 baseline tests and everything closed in Gates 5B1A/5B1A.1/5B2A/5B2B/5B2AB/
   5B2AB.2. Do not touch Will Intake, intake history, Estate Matter authorization, or the
   28-step checklist.
7. Preserve workbook quirks (Medical Aid omission, negative trust rate, hidden alternatives,
   `#DIV/0!` helper cells). Do not "improve" formulas. Preserve with documentation.
8. Do not calculate Estate Duty or CGT — they are manual inputs.
9. Do not display ILB — the visible workbook does not read it.
10. Do not enable staging, AWS S3, production SMTP, identity-manager, historical Postgres, or
    historical Keycloak.
11. Use synthetic customer/estate data only.
12. Do not claim the calculator provides legal, financial, or tax advice.
13. Do not begin Gate 5B2D or 5C. Complete Gate 5B2C and stop.

## Baseline

- Repository root: `C:\Users\renault\Documents\AI\WILLAPP`
- Baseline commit: `18e7511` (`test: formally close wills intake and executor workflow`).
  **Refuse to start** if the working copy does not contain that commit.
- Cut your gate branch from `18e7511`:
  `git checkout -b recovery/gate-5b2c-calculator-workbook-parity 18e7511`

## What you must produce

Follow every task in the original Gate 5B2C prompt (Tasks 1–28). In short:

- Additive migration `Migration_Gate5B2C.sql` — no destructive changes.
- Server-side engine + input/output DTOs + controller with `[Authorize]` + record authorization.
- Versioned ruleset seed with workbook SHA-256 and immutability guard.
- Snapshot persistence (Customer/EstateMatter linked, actor from auth, no client-supplied actor,
  input+output payloads immutable).
- Blazor calculator page following the workbook's section order.
- Excel COM parity harness (PowerShell). Copy workbook → open temp copy → inject synthetic
  scenarios → `Application.Calculate()` → read visible outputs → close + delete temp. Every
  visible output must be parity-tested against Excel. Trust PV path may need a R0.01 tolerance
  due to `double` intermediate; everything else exact.
- Behavioural tests (not source-scan markers). Preserve existing 162 baseline tests. Add the
  parity scenarios from § Task 22.
- 24-file `RECOVERY_GATE5B2C/` documentation set per § Task 27.
- Commit `feat: implement estate calculator workbook parity` on the gate branch. Confirm the
  workbook is not staged and the `.claude/` folder is not staged before committing.

## Correct runtime commands (already de-bugged in the prior audit — do not re-invent)

- Compose: always use the env file. `$compose = @("--env-file",".env.recovery.local","-f","docker-compose.recovery.yml")`
- DB connection env var is `WILLAPP_DB_CONNECTION` — **not** `WILLAPP_APP_DB_CONNECTION`
  (verified in `ConnectionStringProvider.cs`).
- There is **no** `--run-bootstrap-only` CLI flag. Bootstrap runs unconditionally at startup
  when `ASPNETCORE_ENVIRONMENT=Recovery`, then the process serves HTTP. For disposable
  migration probes, run the built DLL directly, poll `/readyz`, then kill the process.
- Demo-lookups env var is `WILLAPP_RECOVERY_DEMO_LOOKUPS`.
- API port on this host is `5081`, frontend `5080`, Keycloak `8081`. Real routes come from
  `RouteProvider.cs` and `EndpointProvider.cs` — read them, don't guess endpoint paths.
- The API container's base image has no `netstat`/`ss`. If you need to inspect connections,
  use `docker exec ... apt-get update && apt-get install -y iproute2` in a disposable run, or
  observe from the host with `Get-NetTCPConnection`.

## When you finish

Produce the final report the Gate 5B2C prompt asks for (items 1–51 in "FINAL RESPONSE"),
including SHA-256, formula counts by class, parity passed/failed/skipped counts, any numerical
differences, and confirmation the workbook was not modified or committed. Then STOP — do not
begin Gate 5B2D or 5C.

Work autonomously. Only stop early for the conditions listed in the original prompt (missing
workbook, structural drift, production credentials required, destructive migration required,
unresolved workbook contradiction).
