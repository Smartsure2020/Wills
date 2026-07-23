# 08 — Test Quality Audit

Test surfaces reviewed:

- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate5B2ATests.cs` (624 lines)
- `Will-Server-master/WillApp.Server.RecoveryTests/RecoveryGate5B2BTests.cs` (570 + 41 audit
  additions = 611 lines)

## Test kinds

Every test in the two files was classified. The behavioural tests exercise real code, not just
source strings; the marker tests are supporting-only.

### Behavioural (exercise the actual code path)

Gate 5B2A: 22 tests. Examples:
- `MissingMandatoryCustomerFieldsAreRejectedOnSubmit`
- `ValidDraftSaveWithIncompleteDataSucceeds`
- `DraftRejectsNegativeCountryId`
- `CompleteRequestPassesSubmissionValidation`
- `BurialCremationExclusivityIsEnforced`
- `LivingWillAndMemorialAreIndependentOfEachOther`
- `OrganDonorFieldsMustBeExplicitlySetWithNoInference`
- `ConditionalExecutorFieldsAreMandatoryWhenOtherExecutorNominated`
- `ExecutorFieldsNotRequiredWhenOtherExecutorNotNominated`
- `EmptySpouseShellIsRejected`, `CompleteSpousePassesValidation`
- `EmptyChildShellIsRejected`, `CompleteChildPassesValidationAndMaidenNameIsOptional`
- `OnlyOneSpouseIsRepresentableOnTheRequestShape` (structural / typeof — but this is a legitimate
  compile-time invariant, so it's a proper structural test rather than a source-scan)
- `MaidenNameIsNeverMandatoryForSpouseOrChildren`

Gate 5B2B: behavioural tests exist for progress calculation, transition validation, template
catalog wording, status enum shape, entity shape, and (from this audit)
`ChecklistItemStatusTextMapsEnumNamesToApprovedDisplayLabels`.

### Marker/source-scan (Part I: reject or replace with behavioural)

Both files include tests that `File.ReadAllText` the migration SQL and controller `.cs` files
and assert substrings such as `Assert.Contains("ADD COLUMN IF NOT EXISTS", script)`. These
appear in:

- `MigrationScriptIsAdditiveAndIdempotent` (both gates)
- `RecoveryBootstrapAppliesMigrationBeforeSeeding` (5B2A)
- `BootstrapSeedsTemplateGuardedOnCodeAndVersionSoRestartsNeverDuplicate` (5B2B)
- `NoTemplateEditEndpointExistsSoUsedTemplatesAreImplicitlyImmutable` (5B2B)
- `WillIntakeControllerStillExposesAllSevenEndpoints` (5B2B)
- `ChecklistTemplateGuardClassExistsBesideTheDocumentedPromise` (audit addition — necessary
  because the guard's real use-case is a defensive throw, not an exercised path in this gate)

**Verdict**: These are "belt and suspenders" tests. Their weakness is well-known — they'd pass
even if the SQL were commented out but present in the file. However, they add value as
regression tripwires that flag when a file/statement disappears, and they compile-in a stable
identifier map. Per the Part I guidance, they are not sufficient proof of functionality **on
their own**; they should be paired with real integration coverage that runs the migration on a
disposable database. That integration coverage is what `13_COMMANDS_RUN.md` (Part K runbook)
must execute on the host.

Meaningful integration coverage that requires PostgreSQL — deferred to the runbook:

- Fresh database migration.
- Upgrade from the pre-Claude schema (`8c7d214`) → 5B2B.
- Upgrade from Gate 5B2A → Gate 5B2B.
- Seed idempotence across two restarts.
- Exactly 28 template items in the seeded template row.
- Full customer/will intake round trip through HTTP.
- Estate Matter transactional 28-item creation.
- Status transitions with append-only history verification.
- Cross-user authorization negative tests via HTTP.

## Coverage against Part I's checklist

| Part I bucket | Behavioural cover in the two files | Needs runtime |
| --- | --- | --- |
| Fresh database migration | Marker tests only | Yes |
| Upgrade from pre-Claude recovery schema | None | Yes |
| Gate 5B2A → Gate 5B2B upgrade | None | Yes |
| Seed idempotence | Marker + bootstrap ordering check | Yes |
| Exactly 28 template items | ✓ `TemplateCatalogHasExactlyTwentyEightOrderedSteps` | — |
| Incomplete draft save | ✓ `ValidDraftSaveWithIncompleteDataSucceeds` | — |
| Draft reopen | Marker only | Yes (HTTP) |
| Mandatory field validation | ✓ many | — |
| Optional fields | ✓ | — |
| Next-of-kin validation | ✓ | — |
| One spouse maximum | ✓ (structural) | — |
| Multiple children | ✓ | — |
| Child removal/update | Missing | Yes (HTTP) |
| Burial/Cremation exclusivity | ✓ | — |
| Living Will / Memorial independence | ✓ | — |
| Donor independence | ✓ | — |
| Executor conditional fields | ✓ | — |
| Review | ✓ | — |
| Submit | Missing behavioural | Yes (HTTP) |
| Submitted metadata | Missing behavioural | Yes (HTTP) |
| Reopen/edit | Missing behavioural | Yes (HTTP) |
| Concurrency conflict | Missing behavioural | Yes (HTTP) |
| Atomic rollback | Missing behavioural | Yes (HTTP) |
| Estate Matter creation | Missing behavioural | Yes (HTTP) |
| Transactional 28-item creation | Missing behavioural | Yes (HTTP) |
| Initial states | ✓ (entity default asserted) | — |
| Done transition | Missing behavioural | Yes (HTTP) |
| N/A transition + required reason | ✓ transition validator; HTTP path missing | Yes (HTTP) |
| Actor / timestamp | Missing behavioural | Yes (HTTP) |
| Date | Missing behavioural | Yes (HTTP) |
| History | Missing behavioural | Yes (HTTP) |
| Stale concurrency conflict | Missing behavioural | Yes (HTTP) |
| Progress | ✓ `ChecklistProgressCalculator` unit tests | — |
| All-N/A neutral progress | ✓ | — |
| Template immutability after use | Marker + guard existence test; HTTP-level cannot exist because no mutation endpoint | — |
| Unauthenticated access | Missing behavioural | Yes (HTTP) |
| Cross-user customer read/write | Missing behavioural | Yes (HTTP) |
| Direct spouse/child/NOK ID substitution | Missing behavioural | Yes (HTTP) |
| Cross-user Matter read/write | Missing behavioural | Yes (HTTP) |
| Checklist item substitution | Missing behavioural | Yes (HTTP) |
| Unauthorized assignment | Missing behavioural | Yes (HTTP) |

## What this audit added

- `ChecklistItemStatusTextMapsEnumNamesToApprovedDisplayLabels` — locks the display-label
  contract for both int and enum inputs.
- `ChecklistTemplateGuardClassExistsBesideTheDocumentedPromise` — ensures the guard class stays
  present. (Not a substitute for behavioural exercise; it just prevents deletion drift.)
- `ChecklistTemplateSeedNotesMatchApprovedPromptWording` — 8 InlineData rows locking the audit
  prompt's confirmed wording for the note strings that had drifted.

## Recommendation

Schedule a follow-up gate to add the integration coverage marked "Missing behavioural" above.
The recovery integration-test method used in existing recovery gates (spin up a disposable
PostgreSQL and run the API in-process) is the appropriate vehicle. This audit does not add
them because they require a running PostgreSQL, which the audit environment did not have.
