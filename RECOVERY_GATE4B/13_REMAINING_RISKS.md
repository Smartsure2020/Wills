# Remaining Risks

Before public staging:

- complete container CVE scanning with Docker Scout, Trivy, or Grype;
- complete visible human browser regression;
- resolve or formally accept the `AutoMapper 12.0.1` transitive advisory pinned by `Ojave.Core`;
- add disposable multi-user HTTP integration tests for cross-user access denial;
- add a client test project or documented bUnit equivalent;
- decide whether to remove or replace `Ojave.Core` to unblock AutoMapper patching;
- keep identity-manager, AWS S3, and production SMTP disabled until explicitly approved.
