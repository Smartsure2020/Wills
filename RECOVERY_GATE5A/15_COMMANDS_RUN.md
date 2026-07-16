# Commands Run

Read-only inspection: repository status/log/branch inventory, targeted configuration searches, and reads of existing recovery Compose, Dockerfiles, server/client configuration, Gate 4B results, bootstrap, storage, and mail code.

Branch operation: `git switch -c recovery/gate-5a-private-staging-prep`.

Package validation: `powershell -File .\scripts\validate-staging-package.ps1` (Compose render with synthetic placeholders; no containers started).

Not run: local workstation staging deployment, Ubuntu VM deployment, external VPS/AWS/remote deployment, DNS, certificate issuance, historical service access, production database/Keycloak/AWS/S3/SMTP access, or teardown.
