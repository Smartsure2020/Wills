# Gate 5B2A -- Lookup Data

## RecoveryDemoLookupCatalog

Demo-only fixture data used for local development and testing. Not for production use.

## ID Range

All recovery demo fixture IDs start at **9001+** to avoid collisions with production seed data.

## Key Relation Type IDs

| Constant | ID | Purpose |
|----------|------|---------|
| SpouseRelationTypeId | 9021 | Identifies spouse relations in Family section |
| ChildRelationTypeId | 9022 | Identifies child relations in Family section |

## Preserved Lookup Rows

The following lookup categories are seeded with demo data:

- **Country** -- synthetic country entries for dropdown population
- **MaritalStatus** -- standard status values (referenced via MartialStatusId column)
- **Wishes** -- burial/cremation preference options

## Important Notes

- These fixtures are **local-only** and exist solely for development/testing
- Production environments must supply their own lookup data
- Fixture IDs are deliberately high (9001+) to prevent conflicts with any production seeding strategy
- The catalog is loaded by `RecoveryDatabaseBootstrap` after migration execution
