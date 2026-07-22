# Gate 5B2A -- Data Model

## Entity Changes

### Customer (modified)

New columns added:

| Column | Type | Notes |
|--------|------|-------|
| Initial | string | e.g. "J" |
| MaidenName | string | nullable |
| Language | string | required at submission |
| IntakeStatus | int | enum, default Draft(0) |
| SubmittedAt | DateTime? | set on Submit |
| SubmittedBy | string? | set on Submit |
| UpdatedAt | DateTime? | set on every update |
| RowVersion | int | optimistic concurrency counter |
| ElevateExecutorNominated | bool? | required at submission |
| OtherExecutorFirstName | string? | conditional on ElevateExecutorNominated=false |
| OtherExecutorLastName | string? | conditional |
| OtherExecutorContact | string? | conditional |

Changed: `WishesId` from `int` to `int?` (nullable) with null guards in mapping.

### NextOfKin (new entity)

1:1 relationship with Customer. Fields: FirstName, LastName, ContactNumber, Relationship.

### CustomerWishes (new entity)

1:1 relationship with Customer. Fields: BurialPreference (bool?), CremationPreference (bool?), LivingWill (bool?), MemorialPreference (string?), RegisteredDonor (bool?), WillDonate (bool?).

### Relation (modified)

New columns: Initial, MaidenName, DateOfBirth, IDNumber.

## IntakeStatus Enum

```
Draft = 0
ReadyForReview = 1
Submitted = 2
```

## Note

The inherited typo "MartialStatusId" (should be "MaritalStatusId") is preserved throughout to avoid a breaking change.
