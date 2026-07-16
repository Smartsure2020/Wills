# Gate 5A Preparation Summary

Status: **PREPARED FOR REVIEW; NOT DEPLOYED**

This branch contains a reproducible, private-staging deployment specification and Compose template derived from the closed Gate 4B recovery candidate. It does not connect to, modify, or reference a historical runtime during preparation.

Current branch: `recovery/gate-5a-private-staging-prep`

Gate 4B baseline: `d8f9344`

The package is not approved for public staging or production. Critical/high container findings and the accepted AutoMapper 12.0.1 advisory remain public-deployment blockers. Deployment also remains blocked until the unresolved infrastructure inputs, private domain, secret mechanism, and storage decision are supplied and approved.

Included:

- isolated network and reverse-proxy architecture;
- staging Compose template with internal-only databases and private Mailpit;
- secret-free environment template;
- fresh Keycloak realm/client design;
- synthetic-data, storage, email, backup, observability, rollback, and acceptance plans;
- local validation record and explicit remaining blockers.

No DNS records, certificates, server changes, remote services, historical databases, historical Keycloak, historical AWS/S3, production SMTP, or real data were used.
