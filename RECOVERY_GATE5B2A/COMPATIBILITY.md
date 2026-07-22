# Gate 5B2A -- Backward Compatibility

## Measures Taken

### WishesId Made Nullable

- Changed from `int` to `int?` on Customer entity
- New intake records may not have a Wishes lookup ID assigned
- Existing records with a WishesId value are unaffected

### Null Guards in CustomerEntityMappings

`CustomerEntityMappings` updated with `?? 0` null guards in 3 places to handle nullable WishesId:

- Mapping from entity to domain model
- Mapping from domain model to entity
- Mapping in list projections

This ensures existing code paths that expect a non-null int continue to function.

### Existing Customer Creation Unaffected

- `AddCustomerCommand` and its handler are unchanged
- The original customer-create flow does not reference any new fields
- New columns have default values or are nullable, so existing inserts succeed

### CustomerConfig Relationships Preserved

- All pre-existing lookup relationship configurations (Country, MaritalStatus, etc.) retained in `CustomerConfig`
- New relationships (NextOfKin, CustomerWishes) added alongside existing ones

### MartialStatusId Typo Preserved

- The column name "MartialStatusId" (should be "MaritalStatusId") exists throughout the codebase
- This typo is **intentionally preserved** in Gate 5B2A to avoid:
  - Breaking existing queries and mappings
  - Requiring a rename migration
  - Disrupting any external integrations referencing the column
- A rename may be considered in a future gate with proper migration support
