# Files Changed

## Application code

- `Will-Server-master/WillApp.Server/DataAccess/Recovery/ExecutorChecklistTemplateV2Catalog.cs`
  (new) — the version-2 template catalog: same 28 steps and wording as version 1's source, new
  code constant reuse, version 2, title "(v2)".
- `Will-Server-master/WillApp.Server/DataAccess/Recovery/RecoveryDatabaseBootstrap.cs` (modified)
  — added `SeedChecklistTemplateV2Async`, called after `SeedChecklistTemplateV1Async` from
  `EnsureCreatedAndSeedAsync`.
- `Will-Server-master/WillApp.Server/Controllers/WillIntake/WillIntakeController.cs` (modified) —
  `CreateDraft` and `ValidateForReview` now write `CustomerIntakeHistory` rows; `Submit`
  distinguishes `"Submitted."` from `"Resubmitted."`; `UpdateDraft`'s post-submission-edit guard
  narrowed to check specifically for a prior `Submitted` event (regression fix — see
  `03_INTAKE_HISTORY_LIFECYCLE.md`).

## Tests

- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate5B2AB2Tests.cs` (new) — 23 test
  cases covering template version 2 and the full intake-history lifecycle.

## Documentation

- `RECOVERY_GATE5B2B/09_BROWSER_ACCEPTANCE.md` (modified) — updated the "Scenario source"
  reference to point at the archived walkthrough's new location.
- `RECOVERY_GATE5B2B/archive/GATE_5B2B_BRIEF.md` (new, moved from repo-root untracked file) —
  labeled historical planning document.
- `RECOVERY_GATE5B2B/archive/BROWSER_ACCEPTANCE_WALKTHROUGH.md` (new, moved from an untracked file
  previously at `RECOVERY_GATE5B2B/BROWSER_ACCEPTANCE_WALKTHROUGH.md`) — labeled historical
  planning document.
- `RECOVERY_GATE5B2AB2/` (new directory, 12 files including this one) — this gate's closure
  documentation.

## Not changed

- No changes to `willapp-client-master/` application code — this gate is server/data-only per its
  scope (checklist template versioning is entirely server-seeded and read generically by the
  existing UI; intake-history writes are server-side).
- No changes to any estate-fee-calculator code (`Calculator.razor`, `Calculator.razor.cs`) — still
  contains only pre-existing unused-field warnings, confirming no calculator work was started.
- No SQL migration script was added — template version 2 required no schema change (the
  `checklist_template`/`checklist_template_item` tables already support multiple versions via the
  `(code, version)` unique index and the nullable `effective_from`/`retired_at` columns added in
  earlier gates).
- No changes to `docker-compose.recovery.yml`, `.env.recovery.example`, or any CI/CD configuration.
