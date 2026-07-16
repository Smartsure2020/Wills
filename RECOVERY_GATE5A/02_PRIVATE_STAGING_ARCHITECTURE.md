# Private Staging Architecture

```text
VPN/IP allowlist -> reverse proxy :443/:80
                    |-> frontend (private network)
                    |-> /api -> API (private network)
                    |-> /auth -> fresh Keycloak (private network)
                    |-> /mail -> Mailpit UI (restricted location)

API -> application PostgreSQL (internal only)
API -> Keycloak PostgreSQL (not directly)
API -> staging-only document adapter/volume (no historical AWS)
Backup job -> encrypted off-host backup destination
Monitoring -> approved private monitoring destination
```

Only the reverse proxy publishes ports. PostgreSQL publishes none. Mailpit SMTP/UI and Keycloak admin are reachable only over the private Docker network and through explicitly restricted proxy locations. The Docker networks are separated into `staging-edge` and `staging-internal`; outbound access is denied by host firewall and network policy except for approved image/package, TLS renewal, backup, and monitoring dependencies.

Volumes must be encrypted by the host/storage provider. Synthetic data only. The API keeps Gate 4B authentication, audience/azp, CORS, record authorization, and no-new-privileges controls.
