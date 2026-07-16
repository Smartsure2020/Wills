# Synthetic Test Data Plan

Use generated identifiers and `.invalid`/reserved local addresses only. Never use real names, identity numbers, addresses, wills, documents, or customer email addresses.

| Fixture | Quantity | Purpose |
|---|---:|---|
| Staging administrator | 1 | Manage-all authorization checks |
| Ordinary staging users | 2 | Cross-user isolation checks |
| Customers | 2 | One owned by each ordinary user |
| Calculation | 1 | Calculation read/write smoke test |
| Template | 1 | Template read/write guard test |
| Flow | 1 | Flow ownership and lifecycle test |
| Executor entry | 1 | Executor-flow authorization test |
| Document metadata | 1 | Harmless `synthetic-placeholder.txt`, bounded size/type |

The identity IDs are generated UUIDs and must match the fresh staging Keycloak users. Seed order: realm/users, account rows, customers, template, calculation, flow, executor entry, then document metadata. Test that user A cannot list, read, mutate, upload to, or download user B's records; administrator access is tested separately.
