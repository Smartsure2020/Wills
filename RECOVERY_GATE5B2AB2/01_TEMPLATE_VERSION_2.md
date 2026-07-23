# Template Version 2

## Why

The live shared recovery database's `checklist_template` row for `EXECUTOR_28` version 1 was
seeded on 2026-07-22, before a source-level wording fix landed in
`ExecutorChecklistTemplateV1Catalog.cs` (item 5's note: `"In deceased's name"` →
`"In the deceased's name"`). `SeedChecklistTemplateV1Async` guards on `(code, version)` and never
re-seeds an existing template row, so the live database kept the stale wording even after the
source was fixed — first identified in the Gate 5B2AB audit
(`RECOVERY_GATE5B2AB_AUDIT/13_COMMANDS_RUN.md`, section B.8) and confirmed still present at the
start of this gate (two Estate Matters already reference version 1, per
`02_VERSION_1_PRESERVATION.md`).

Because a template becomes immutable once any `ChecklistInstance` references it
(`ChecklistTemplateGuard`, doc comment on `ChecklistTemplate.cs`), version 1's rows cannot be
edited in place. The fix is a new version.

## What was added

- **File:** `Will-Server-master/WillApp.Server/DataAccess/Recovery/ExecutorChecklistTemplateV2Catalog.cs`
  - `TemplateCode = "EXECUTOR_28"` (same code as v1 — shares the `ExecutorChecklistTemplateV1Catalog.TemplateCode` constant)
  - `TemplateVersion = 2`
  - `TemplateTitle = "Executor Administration Checklist (v2)"`
  - 28 steps, identical content to `ExecutorChecklistTemplateV1Catalog.Steps` (the source catalog
    already carries the corrected wording — v2 exists to get that wording into the *database*,
    not to change the approved wording again).
- **Method:** `SeedChecklistTemplateV2Async` in `RecoveryDatabaseBootstrap.cs`, called from
  `EnsureCreatedAndSeedAsync` immediately after `SeedChecklistTemplateV1Async`.
  - Guarded on `(Code, Version)` exactly like the v1 seeder — a second call is a no-op.
  - On first creation only: inserts the v2 template row (`EffectiveFrom = null`,
    `ApprovalStatus = ManagementSupplied`, `DateCreated = DateTime.UtcNow`) and its 28
    `ChecklistTemplateItem` rows (`LegalReviewStatus = ManagementSuppliedUnverified`), then sets
    `RetiredAt = DateTime.UtcNow` on the version-1 template row (metadata only — no item rows
    touched).

## Why this makes new Estate Matters select v2 automatically

`EstateMatterController.Create` already selected the checklist template with:

```csharp
var activeTemplate = await _context.ChecklistTemplate
    .Where(t => t.Code == ExecutorChecklistTemplateV1Catalog.TemplateCode && t.RetiredAt == null)
    .OrderByDescending(t => t.Version)
    .FirstOrDefaultAsync(cancellationToken);
```

No controller change was needed. Once v2 exists and v1 is retired, this query has exactly one
candidate row (v2) — and would have already preferred v2 over v1 by version-ordering alone even
without the retirement, since `OrderByDescending(Version)` always wins. Retiring v1 is the extra
safety margin: it also protects a hypothetical future where v2's seed fails to run for some
environment-specific reason, so v1 never gets silently re-selected as "highest surviving version."

## Live verification

Confirmed against the live shared recovery database after rebuild (see `05_DATABASE_RESULTS.md`
for full output) and via a real authenticated `POST /api/EstateMatter/Create` call:

```
templateCode: EXECUTOR_28   templateVersion: 2
item count: 28
item5 note: "In the deceased's name"
all statuses ToDo: True
```

## Tests

`Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate5B2AB2Tests.cs` — 22 new test cases
(14 facts + 8 theory cases), covering:

- Exactly 28 ordered steps in v2 (`TemplateCatalogV2HasExactlyTwentyEightOrderedSteps`).
- Code/version/title (`TemplateCatalogV2CodeVersionAndTitleAreCorrect`).
- All 8 audit-locked note strings, via `[Theory]` (`TemplateCatalogV2NotesMatchApprovedPromptWording`).
- v2's content is identical to v1's (`TemplateCatalogV2StepsAreIdenticalInContentToV1`).
- v1's catalog is untouched (`TemplateCatalogV1StepsRemainUnchangedAfterV2WasIntroduced`).
- The seed method never mutates or removes v1 rows, only sets `RetiredAt`
  (`SeedV2NeverRemovesOrUpdatesVersion1TemplateOrItemRows`).
- New Estate Matters resolve to v2 via the existing selection query
  (`EstateMatterCreationSelectsHighestNonRetiredVersionWhichBecomesV2AfterSeeding`).
- Restart does not duplicate v2, and the retire-v1 step only runs inside the one-time creation
  guard (`BootstrapSeedsTemplateV2GuardedOnCodeAndVersionSoRestartsNeverDuplicate`).
- No mutation endpoint exists for either template version
  (`NoTemplateEditEndpointExistsForEitherTemplateVersion`,
  `ChecklistTemplateGuardRejectsMutationOfAnyInstantiatedTemplateRegardlessOfVersion`).
