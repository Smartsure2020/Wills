# Blockers For Gate 3

Gate 3 remains blocked until the missing recovery assets are obtained or formally approved for reconstruction.

## Required

- Verified application PostgreSQL schema or backup.
- Required seed and lookup data.
- Keycloak realm export or explicit reconstruction approval.
- identity-manager source/config or explicit replacement approval.
- Review of the automatic Quartz mail routine before schema reconstruction.

## Observed In Gate 2

- API can start without app schema.
- App DB has `0` public schema tables.
- Quartz mail routine immediately reveals the missing `mail` table.
- Keycloak created its own default local master/bootstrap state, but no application realm was created.
