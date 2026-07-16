# Remaining Risks

Still accepted only for isolated private staging:

- critical container CVEs remain in every unique runtime image;
- high runtime CVEs remain in every unique runtime image;
- fixable critical/high container findings are reported by Scout, but no base-image or package changes were made in final closure;
- the `AutoMapper 12.0.1` transitive advisory pinned by `Ojave.Core` is accepted for isolated private staging only and remains a blocker before public staging or production;
- the database is a fresh recovery database and does not include historical production data;
- historical data recovery remains pending and was not started;
- cross-user smoke could not be fully exercised against historical roles/data because only the local recovery administrator exists in the fresh database;
- disposable multi-user HTTP integration tests for cross-user access denial still need to be added;
- a client test project or documented bUnit equivalent is still pending;
- identity-manager remains disabled;
- AWS S3 remains disabled;
- production SMTP/email remains disabled;
- package advisories beyond the approved Gate 4B patch set are deferred to a later gate;
- container image remediation requires a separate compatibility proposal before any package, base-image, or third-party image changes.

Not approved:

- public staging;
- production deployment;
- historical database restoration;
- AWS/S3 activation;
- production email activation;
- identity-manager restoration;
- broad package upgrades or security hardening outside the approved gate.
