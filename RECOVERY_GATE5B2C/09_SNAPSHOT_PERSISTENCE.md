# 09 — Snapshot Persistence

## Entity

`EstateCalculationSnapshot` (table `estate_calculation_snapshot`) — insert-only, no update/delete
path exposed anywhere in the application, mirroring `CustomerIntakeHistory`'s audit-trail
convention exactly.

| Column | Notes |
| --- | --- |
| `ruleset_id` | FK, NOT NULL — every snapshot is pinned to the exact ruleset version used |
| `customer_id` | FK, nullable |
| `estate_matter_id` | FK, nullable |
| `created_by` | FK to `account`, always the authenticated caller — never client-supplied |
| `date_created` | server `DateTime.UtcNow` |
| `label` | optional free-text, client-supplied |
| `input_payload_json` | normalized `EstateCalculatorInput`, `System.Text.Json` serialized |
| `output_payload_json` | normalized `EstateCalculatorOutput`, **recomputed server-side**, never trusted from the client |
| `workbook_sha256` | copied from the ruleset row at save time — the snapshot stays self-describing even if a later ruleset version is seeded and the original is retired |

At least one of `customer_id`/`estate_matter_id` must be supplied (`Save` returns 400 otherwise —
verified live, see `19_BROWSER_ACCEPTANCE.md`).

## Actor provenance

`EstateCalculatorController.Save` reads the actor from `ICurrentUserService.AccountId` (resolved
from the validated Keycloak JWT), never from the request body. `EstateCalculatorSaveRequest` has
no `CreatedBy`/`ActorAccountId` property at all — there is nothing in the wire format a client
could even attempt to spoof.

## Output is recomputed, not trusted

`Save` calls `EstateCalculatorEngine.Calculate(request.Input, snapshot)` itself — the same engine
`Calculate` uses — rather than accepting a client-supplied `Output`. A tampered or stale client
output can never be persisted; only what the server itself computes for the given input reaches
the database. Verified live: the `Save` response's `Output` matched a same-input `Calculate` call
byte-for-byte in the browser-acceptance walkthrough.

## Immutability

No endpoint updates or deletes a snapshot. `input_payload_json`/`output_payload_json` are set once
at insert time and never touched again — matching the "immutable" requirement from the gate
prompt's snapshot-persistence boundary.
