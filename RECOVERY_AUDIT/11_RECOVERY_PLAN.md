# Recovery Plan

## Gate 1 - Establish Repeatable Local Builds

- Put both source folders under company-controlled version control.
- Pin SDK to latest .NET 8 patch without `latestMajor`.
- Capture NuGet and npm dependency sources.
- Confirm `Ojave.Core` licensing and redistribution rights.
- Add CI build for client and API.

Approval required before code changes.

## Gate 2 - Reconstruct Disposable Local Infrastructure

- Create local-only Docker Compose for API, frontend, PostgreSQL, Keycloak, and mail capture.
- Use dummy secrets.
- Do not connect to old production services.

## Gate 3 - Restore Or Reconstruct Database And Keycloak Configuration

- Obtain production/staging database backup or verified schema.
- Obtain Keycloak realm export and identity-manager source/config.
- Compare EF model to recovered schema.
- Reconstruct lookup/seed data only with business approval.

## Gate 4 - Security Repair And Tests

- Replace default-password identity creation.
- Move identity provisioning server-side.
- Use OIDC discovery/JWKS and audience validation.
- Fix CORS.
- Add record-level authorization tests for customers, documents, flows, and accounts.
- Patch vulnerable packages inside .NET 8 baseline.

## Gate 5 - Staging Deployment And User Acceptance Testing

- Deploy isolated staging.
- Restore sanitized data or approved test data.
- Validate login, user provisioning, customer workflows, document upload/download, mail queue, and backup/restore.

## Gate 6 - Production Migration, Backups, Monitoring, Handover

- Rotate all historical credentials.
- Migrate data with rollback plan.
- Enable monitoring, structured logs, backup alerts, and access reviews.
- Document operational runbooks.

## Gate 7 - Separate .NET 10 Upgrade

- Branch after recovery stabilizes.
- Upgrade packages deliberately.
- Run compatibility and regression tests.
- Do not combine with security recovery.

