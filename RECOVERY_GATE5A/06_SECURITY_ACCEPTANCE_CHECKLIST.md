# Security Acceptance Checklist

- [ ] Private staging owner approved deployment.
- [ ] VPN/IP restriction tested; no public exposure.
- [ ] Synthetic data only; no historical imports.
- [ ] Databases publish no host ports.
- [ ] Mailpit UI/SMTP are private and production recipients are blocked.
- [ ] Keycloak admin is VPN/IP restricted.
- [ ] Valid HTTPS certificate and renewal are configured.
- [ ] HTTP redirects to HTTPS; HSTS enabled only on actual HTTPS staging.
- [ ] CORS contains the exact staging frontend origin only.
- [ ] Keycloak redirect URIs and web origins are exact, non-wildcard staging values.
- [ ] Audience and azp validation remain strict.
- [ ] Passwords/tokens/keys/certificates are external to source control.
- [ ] Backups, checksum verification, and restore test are enabled.
- [ ] Monitoring and alerts are enabled without token/password/PII leakage.
- [ ] Critical/high container CVEs are formally acknowledged as staging-only blockers.
- [ ] AutoMapper 12.0.1 advisory is formally acknowledged as a public/production blocker.
- [ ] No historical endpoint, AWS, SMTP, Keycloak, or identity-manager references are active.
- [ ] Rollback has been tested.
