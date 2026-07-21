# Demo Seed Design

The catalog is defined in `RecoveryDemoLookupCatalog` and is enabled only when both conditions hold:

1. The host environment is `Recovery`.
2. `Recovery:EnableDemoLookups` is explicitly `true`.

Compose maps this to `WILLAPP_RECOVERY_DEMO_LOOKUPS`, defaulting to `false`. The example environment file documents the opt-in. Ordinary recovery therefore remains an empty fresh-database experience unless the operator deliberately enables the demo fixtures.

## Fixture rows

| Table | Stable IDs | Values |
|---|---:|---|
| `country` | 9001 | South Africa (Recovery demo only) |
| `marital_status` | 9011-9014 | Single, Married, Divorced, Widowed (Recovery demo only) |
| `relation_type` | 9021-9024 | Spouse, Child, Next of Kin, Other (Recovery demo only) |
| `wishes` | 9031 | Not specified - pending management decision |

Seeding is idempotent: an existing stable ID or matching description prevents insertion, and the bootstrap never deletes or overwrites rows. The API smoke test observed one country, four marital statuses, four relation types and one wishes row after restart.

These rows are strictly local demonstration fixtures. They must be replaced or separately approved before any non-recovery environment uses lookup master data.
