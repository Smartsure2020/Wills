# Gate 5B2A -- Validation

## WillIntakeValidator

Two validation levels enforced by `WillIntakeValidator`.

### ValidateDraft

Minimal checks allowing incomplete saves:

- CountryId >= 0

### ValidateForSubmission

Full mandatory-field enforcement. All of the following must pass:

**Personal Details (required)**
- IDNumber -- non-empty
- DateOfBirth -- non-empty
- Title -- non-empty
- Initial -- non-empty
- FirstName -- non-empty
- LastName -- non-empty
- ContactNumber -- non-empty
- Email -- non-empty, valid format
- CountryId > 0
- Language -- non-empty

**Next of Kin (required)**
- NextOfKin entity must exist with FirstName, LastName, ContactNumber, Relationship all populated

**Wishes**
- Burial and Cremation are mutually exclusive (cannot both be true)
- RegisteredDonor must be explicitly set (not null)
- WillDonate must be explicitly set (not null)
- LivingWill and MemorialPreference are independent -- no mutual constraint

**Executor Nomination**
- ElevateExecutorNominated must be explicitly set (not null)
- If ElevateExecutorNominated = false: OtherExecutorFirstName, OtherExecutorLastName, OtherExecutorContact are all required

**Spouse (optional but validated if present)**
- If a spouse relation exists, it cannot be an empty shell (must have at least FirstName and LastName)

**Children (each validated if present)**
- Each child relation cannot be an empty shell (must have at least FirstName and LastName)
- MaidenName is optional on all relations
