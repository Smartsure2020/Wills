# Staging Compose Configuration

The executable package is `docker-compose.staging.yml`; use it only with a secret-injected `.env.staging` created outside Git. The committed `.env.staging.example` contains placeholders only.

The reverse proxy is the only published service. Database, API, Keycloak, frontend, Mailpit, and storage ports are internal. All services have health checks where supported, restart policies, no-new-privileges, pinned image tags, named volumes, and documented resource recommendations. Host firewall and VPN controls remain mandatory because Docker network isolation is not a substitute for host isolation.
