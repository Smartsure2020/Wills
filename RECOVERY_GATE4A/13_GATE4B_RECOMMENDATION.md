# Gate 4B Recommendation

Recommended next gate: isolated staging rehearsal, not historical restoration yet.

Gate 4B should do:

- Resolve or explicitly risk-accept remaining authorization matrix follow-ups.
- Decide whether to patch dependencies before staging.
- Run container vulnerability scanning with working tooling.
- Add a proper API integration test host for authenticated/unauthorized endpoint tests.
- Add audit logging for administrative account operations.
- Decide whether document password fields remain valid product behavior.
- Prepare isolated staging configuration with no historical credentials.
- Repeat visible-browser regression after isolated staging build.

Gate 4B must not do without explicit approval:

- Historical database recovery.
- Public production deployment.
- Production email.
- AWS S3 production storage.
- Historical identity-manager restoration.
- .NET 10 upgrade.

Gate 3B/historical recovery remains a separate decision.
