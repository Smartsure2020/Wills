# 19 — Browser / Deployment Acceptance

## Environment isolation

A shared `willapp-recovery` Docker Compose project (project working dir: the main checkout, not
this worktree) was already running when this gate started — frontend `:5080`, API `:5081`,
Keycloak `:8081`, Postgres ×2, mailpit. That stack belongs to the main checkout and was **never
touched**: not stopped, not rebuilt, not restarted. All verification below ran against a
separately-named, separately-ported Compose project (`willapp-gate5b2c`) built from this
worktree's code, using distinct host ports (frontend `5090`, API `5091`) and its own disposable
Postgres — while reusing the *shared* Keycloak instance (read-only usage: token issuance and one
additive test-user creation, both non-destructive to the realm's existing users) so a second full
Keycloak realm didn't need to be bootstrapped from scratch.

## What was built and started

```
docker compose -p willapp-gate5b2c --env-file .env.gate5b2c.local -f docker-compose.recovery.yml \
  up -d --build postgres-app mailpit api
docker compose -p willapp-gate5b2c --env-file .env.gate5b2c.local -f docker-compose.recovery.yml \
  up -d --build --no-deps frontend
```

Both builds succeeded (0 errors) after reverting an unrelated `packages.lock.json` drift — see
`21_FILES_CHANGED.md` note. All 4 containers reached `healthy`.

## Authenticated API walkthrough (real Keycloak JWT, real Postgres, real HTTP)

A dedicated Keycloak test user (`gate5b2c-test-user`, realm `elevate-protector`, created for this
gate only, deleted at the end of the run) obtained a real access token via the OAuth2 Resource
Owner Password Credentials grant against the shared Keycloak instance, exactly as prior gates'
audits did (`RECOVERY_GATE5B2AB2/10_COMMANDS_RUN.md` § uses the identical pattern).

| Request | Result |
| --- | --- |
| `POST /api/EstateCalculator/Calculate`, no `Authorization` header | **401** |
| `POST /api/EstateCalculator/Calculate`, valid JWT, Bronze plan / R500,000 estate / gazette advert / R250k-R400k band | **200** — `F16=20125.00, G6=40, G13=600, G14=200, G63=840, J4=149620 (Bronze MIB), K4=9576 (Bronze EOP), J6=129495` — hand-verified against the ruleset's Bronze row and the master-fee formula |
| `POST /api/EstateCalculator/Save`, no `CustomerId`/`EstateMatterId` | **400** |
| `POST /api/EstateCalculator/Save`, `CustomerId=2` (synthetic customer, inserted directly for this test), same input as above | **200** — `id: 1`, `output` byte-identical to the standalone `Calculate` response for the same input (proves the server recomputes rather than trusting a client value) |
| `GET /api/EstateCalculator/Get?snapshotId=1`, valid JWT | **200** — same snapshot returned |
| `GET /api/EstateCalculator/Get?snapshotId=99999` (nonexistent), valid JWT | **403** — expected; see `10_AUTHORIZATION.md` for why this is 403 not 404 |
| `GET /api/EstateCalculator/List?customerId=2`, valid JWT | **200** — 1 row, `totalFees: 20125.00, totalDisbursements: 840.00000000, lifeCoverNeed: 0` matching the saved snapshot |

## Frontend / deployment wiring

| Check | Result |
| --- | --- |
| `GET http://localhost:5090/` (SPA host page) | **200**, `<title>Elevate</title>` |
| `GET http://localhost:5090/estate/calculator` | **200** (Blazor WASM client-side routing — the host page is served for any app route; actual routing happens after WASM boot) |
| `GET http://localhost:5090/_framework/blazor.boot.json` lists `WillApp.Client.wasm` | confirmed |
| `GET http://localhost:5090/_framework/WillApp.Client.wasm` | **200** — the compiled client assembly containing `EstateCalculatorPage` is present and served |

## What was **not** performed, and why

A full interactive, click-driven browser walkthrough (loading the page in a real browser,
filling in the 14-section form, clicking Calculate, visually confirming the results panel, clicking
Save) was **not** performed — this environment has no browser-automation tool available to this
session. In its place, the *authenticated API round trip* — which is where all of this gate's
actual business logic lives, per boundary #4 ("server-side authoritative calculator, client is
presentation only") — was exercised end to end with a real bearer token issued by the real
Keycloak instance and a real Postgres-backed persistence layer, plus confirmation that the
compiled client bundle serving that exact API is deployed and reachable. The client's `.razor`/
`.razor.cs` logic itself was verified by `dotnet build` (0 errors) and manual code review against
the workbook's I/O contract (`05_INPUT_OUTPUT_CONTRACT.md`, `12_BLAZOR_UI.md`) rather than a
rendered screenshot. This gap is recorded honestly in `23_REMAINING_LIMITATIONS.md`.

## Cleanup (verified)

```
docker compose -p willapp-gate5b2c --env-file .env.gate5b2c.local -f docker-compose.recovery.yml down -v
# deleted the gate5b2c-test-user via the Keycloak admin API
```

All 4 `willapp-gate5b2c-*` containers, both anonymous volumes, and both networks were removed.
The shared `willapp-recovery-*` stack (6 containers) was confirmed still running, unmodified,
throughout and after this gate's work.
