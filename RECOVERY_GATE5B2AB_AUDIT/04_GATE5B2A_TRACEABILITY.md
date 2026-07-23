# 04 — Gate 5B2A Will-Intake Requirements Traceability

Status legend: **Correct** / **Partial** / **Missing** / **Incorrect** / **Invented** /
**Security concern**. "Source" abbreviations: **WB** = "Database - Required Fields &
Flow.xlsx"; **P** = audit prompt (source-of-truth priority 1).

## Personal (mandatory)

| # | Requirement | Source | DB column | EF property | DTO | API | Server validation | Client field | Auth | Test | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | ID Number | WB R5 / P | `customer.id_number` | `Customer.IDNumber` | `WillIntakeCreateRequest.IDNumber`, `WillIntakeResponse.IDNumber` | `POST /intake/draft`, `PUT /intake/{id}` | `ValidateCustomer: IDNumber required` | `WillIntakePage` id-number input | `[Authorize]` + owner-only via `CanAccessCustomerAsync` | `MissingMandatoryCustomerFieldsAreRejectedOnSubmit` | Correct |
| 2 | Date of Birth | WB R6 / P | `customer.date_of_birth` | `Customer.DateOfBirth` | `.DateOfBirth` | as above | `DateOfBirth is required` | date picker | as above | `CompleteRequestPassesSubmissionValidation` | Correct |
| 3 | Title | WB R7 / P | `customer.title` | `Customer.Title` | `.Title` | as above | `Title is required` | title select | as above | ✓ | Correct |
| 4 | Initial | WB R8 / P | `customer.initial` (added 5B2A) | `Customer.Initial` | `.Initial` | as above | `Initial is required` | initial input | as above | ✓ | Correct |
| 5 | Full Names | WB R9 / P | `customer.first_name` | `Customer.FirstName` | `.FirstName` | as above | `FirstName is required` | full-names input | as above | ✓ | Correct |
| 6 | Surname | WB R10 / P | `customer.last_name` | `Customer.LastName` | `.LastName` | as above | `LastName is required` | surname input | as above | ✓ | Correct |
| 7 | Maiden Name (when applicable) | WB R11 / P | `customer.maiden_name` (added 5B2A) | `Customer.MaidenName` | `.MaidenName` | as above | Optional (never required) | maiden-name input | as above | `MaidenNameIsNeverMandatoryForSpouseOrChildren` | Correct |
| 8 | Contact Cell Number | WB R13 / P | `customer.contact_number` | `Customer.ContactNumber` | `.ContactNumber` | as above | `ContactNumber is required` | contact-number input | as above | ✓ | Correct |
| 9 | Email Address | WB R14 / P | `customer.email` | `Customer.Email` | `.Email` | as above | `Email is required` | email input | as above | ✓ | Correct |
| 10 | Country of Citizenship | WB R15 / P | `customer.country_id` | `Customer.CountryId` | `.CountryId` | as above | `CountryId is required` (>0) | country select from lookup | as above | ✓ | Correct |

## Other (Language mandatory; rest optional)

| # | Requirement | Source | DB column | EF property | Type | Validation | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 11 | Language | WB R17 / P mandatory | `customer.language` (added 5B2A) | `Customer.Language` (string) | non-null string | `Language is required` on submit | Correct |
| 12 | Marital Status (Single/Married/Divorced/Widowed) | WB R18 / P optional | `customer.marital_status_id` (nullable via 5B2A migration) | `Customer.MartialStatusId` (nullable int) | lookup FK | optional; empty allowed on draft and submit | Correct |
| 13 | Smoker Status (Non/Smoker) | WB R19 / P optional | `customer.is_smoker` | `Customer.IsSmoker` (bool) | boolean | none | Correct |
| 14 | Highest Education | WB R20 / P optional | `customer.highest_education` | `Customer.HighestEducation` | string | none | Correct |
| 15 | Occupation | WB R21 / P optional | `customer.occupation` | `Customer.Occupation` | string | none | Correct |
| 16 | Monthly Income | WB R22 / P optional; **decimal** | `customer.monthly_income` (`numeric`) | `Customer.MonthlyIncome` (**decimal**) | decimal | none | Correct |

## Next of Kin (mandatory before submit)

| # | Requirement | Source | Column | EF property | Validation | Test |
| --- | --- | --- | --- | --- | --- | --- |
| 17 | Name | WB R24 / P | `next_of_kin.name` | `NextOfKin.Name` | `NextOfKin.Name is required.` | `CompleteRequestPassesSubmissionValidation` |
| 18 | Cell Number | WB R25 / P | `next_of_kin.cell_number` | `.CellNumber` | required | ✓ |
| 19 | Email Address | WB R26 / P | `next_of_kin.email_address` | `.EmailAddress` | required | ✓ |
| 20 | Relationship | WB R27 / P | `next_of_kin.relationship` | `.Relationship` | required | ✓ |

Table `next_of_kin` has `CREATE UNIQUE INDEX ix_next_of_kin_customer_id` — one NOK per customer.

## Wishes (approved model)

| Requirement | Source | Model | Status |
| --- | --- | --- | --- |
| Burial or Cremation, exactly one, never both | WB R49 / P | `CustomerWishes.FuneralMethod` (`"Burial"` \| `"Cremation"`); `WillIntakeValidator.ValidateWishes` enforces exclusivity | Correct |
| Living Will independent boolean | P | `CustomerWishes.LivingWill` (bool) | Correct |
| Memorial independent boolean | P | `CustomerWishes.Memorial` (bool) | Correct |
| Remove temporary single Wishes dropdown from final workflow | P | `WillIntakePage.razor` uses the structured model; the inherited `CustomerAddPage.razor` still shows the old dropdown but is no longer linked from `NavMenu` (only `intake/list` and `estate/list` are exposed). | Partial — see `09_DEVIATIONS_FOUND_AND_FIXED.md` deferred item 3. |
| Retain `WishesId` compatibility column, do not delete destructively | P | `customer.wishes_id` retained, made nullable via `ALTER TABLE customer ALTER COLUMN wishes_id DROP NOT NULL;` | Correct |
| Behavioural tests | | `BurialCremationExclusivityIsEnforced`, `LivingWillAndMemorialAreIndependentOfEachOther` | Correct |

## Organ donor

| Requirement | Source | Model | Status |
| --- | --- | --- | --- |
| Registered Organ Donor Yes/No | WB R51 / P | `Customer.RegisteredDonor` (bool); required on submit via nullable `bool?` in request | Correct |
| Wants to Donate Organs Yes/No | WB R52 / P | `Customer.WillDonate` (bool); required on submit | Correct |
| No inference between the two | P | Independent booleans; both must be explicitly set on submit | Correct — `OrganDonorFieldsMustBeExplicitlySetWithNoInference` |

## Executor nomination

| Requirement | Source | Model | Status |
| --- | --- | --- | --- |
| Elevate nominated Yes/No | WB R54 / P | `Customer.ElevateExecutorNominated` (`bool?`) | Correct |
| Other executor nominated Yes/No | WB R55 / P | `Customer.OtherExecutorNominated` (`bool?`) | Correct |
| Other Executor Name mandatory when Other = Yes | P | `Customer.OtherExecutorName` string; `ValidateExecutor` conditional | Correct — `ConditionalExecutorFieldsAreMandatoryWhenOtherExecutorNominated` |
| Other Executor Relationship mandatory when Other = Yes | P | `Customer.OtherExecutorRelationship` string; conditional | Correct |
| Name and relationship cleared/ignored when Other = No | P | Fields nullable; validator ignores them when `OtherExecutorNominated == false` | Correct — `ExecutorFieldsNotRequiredWhenOtherExecutorNotNominated` |
| No ranking, primary/secondary, percentage or alternate-executor semantics invented | P | No such columns/fields exist | Correct |

## Optional Spouse

| Requirement | Source | Model | Status |
| --- | --- | --- | --- |
| Maximum one spouse | P | `WillIntakeCreateRequest.Spouse` is a single-valued property, not a list — structural compile-time guarantee | Correct — `OnlyOneSpouseIsRepresentableOnTheRequestShape` |
| All approved spouse fields (ID/DOB/Title/Initial/Full Names/Surname/Maiden Name/Cell/Email) | WB R29–R38 / P | `SpouseRequest` mirrors these fields | Correct |
| No auto-creation solely because Marital Status is Married | P | `WillIntakeController.CreateDraft`/`UpdateDraft` write a spouse row only when the request contains one | Correct |
| Reject empty spouse shell | P | `WillIntakeValidator.IsEmptyShell(SpouseRequest)` returns true when all fields blank; validator surfaces "empty shell" error | Correct — `EmptySpouseShellIsRejected` |

## Optional Children (0..n)

| Requirement | Source | Model | Status |
| --- | --- | --- | --- |
| Zero or more children | P | `WillIntakeCreateRequest.Children` is `List<ChildRequest>` | Correct |
| Approved per-child fields (DOB, Title, Initial, Full Names, Surname, Maiden Name) | WB R40–R45 / P | `ChildRequest` mirrors these | Correct |
| No ID number, cellphone, email, beneficiary %, inheritance %, guardian, trust age, substitute guardian | P | Absent from `ChildRequest` and `Relation` entity's child-facing fields | Correct |
| Reject empty child shells | P | `WillIntakeValidator.IsEmptyShell(ChildRequest)` + surfaces error | Correct — `EmptyChildShellIsRejected` |
| Preserve child ordering where useful for display | P | Children are written in submission order (list index); `Order` field on `Relation` carries index; server does not re-sort | Correct |

## Minor children

| Requirement | Source | Model | Status |
| --- | --- | --- | --- |
| Do not invent any minor-child fields or workflow | P (§ Minor Children) | No minor-child DTO, entity, table, endpoint, page or validation exists in the tree | Correct — nothing invented |

## Workflow: Draft → Ready for Review → Submitted

| Requirement | Source | Impl | Status |
| --- | --- | --- | --- |
| Exactly three statuses | P | `IntakeStatus { Draft = 0, ReadyForReview = 1, Submitted = 2 }` | Correct — `IntakeStatusEnumHasExpectedOrdinalValues` |
| Draft saved while incomplete | P | `WillIntakeValidator.ValidateDraft` accepts sparse requests; `CreateDraft`/`UpdateDraft` write partial data | Correct — `ValidDraftSaveWithIncompleteDataSucceeds` |
| Preserves all entered data | P | `ApplyRequestToCustomer` copies every submitted field into `Customer` | Correct |
| Editable by authorized user | P | `UpdateDraft` requires `CanAccessCustomerAsync` and rejects non-owners with `Forbid()` | Correct |
| Ready for Review runs full validation | P | `ValidateForReview` endpoint invokes `WillIntakeValidator.ValidateForSubmission` and returns 400 on any missing field | Correct |
| Submit persists SubmittedAt + SubmittedBy | P | `Customer.SubmittedAt` and `.SubmittedBy` are set from `DateTime.Now` and `_currentUserService.AccountId` in the `Submit` endpoint | Correct |
| Cannot be silently overwritten | P | `UpdateDraft` refuses when status is not `Draft` or `ReadyForReview`: "Only draft will intakes can be updated. Reopen a submitted intake first." | Correct |
| Explicit authorized reopen | P | `Reopen` endpoint requires `CanAccessCustomerAsync` and toggles status back to `Draft`; audit fields (`UpdatedAt`) advance | Correct |
| Optimistic concurrency | P | `Customer.RowVersion` incremented on every write; `UpdateDraft` compares against `request.RowVersion` when supplied and returns 409 on mismatch | Correct |
| No additional states invented | P | Only `Draft`/`ReadyForReview`/`Submitted` exist in the enum | Correct |

## Authorization and privacy

| Requirement | Source | Impl | Status |
| --- | --- | --- | --- |
| Every intake read/write enforces record authorization | P | `[Authorize]` at class level; `Get`/`UpdateDraft`/`ValidateForReview`/`Submit`/`Reopen` all call `CanAccessCustomerAsync` | Correct |
| Broad customer lists don't include IDNumber, income, donor, family or wishes | P | The **new** `WillIntakeController.List` projects only `{Id, FirstName, LastName, IntakeStatus, DateCreated}` — safe | Correct for the new endpoint |
| Detail endpoints expose sensitive fields only to authorized users | P | `Get` refuses without `CanAccessCustomerAsync` | Correct |
| Child/spouse/next-of-kin IDs cannot bypass customer authorization | P | 5B2A endpoints do not expose direct child/spouse/NOK ID surfaces — they are only reachable via the customer/intake ID | Correct |
| DTOs do not over-post owner/account/user fields | P | `WillIntakeCreateRequest` does not accept `CreatedBy`, `AssignedTo` or `SubmittedBy`; the controller assigns those from `_currentUserService.AccountId` | Correct |
| Audit actors derived from authentication | P | `SubmittedBy`, `CreatedBy`, `AssignedTo` all come from `_currentUserService.AccountId` | Correct |

## Summary

- Correct: 42
- Partial: 1 (temporary Wishes dropdown page still exists at `/customer/add` but is not linked)
- Missing: 0
- Incorrect: 0
- Invented: 0
- Security concern: 0 introduced by 5B2A (inherited `CustomerDto` PII issue tracked separately)
