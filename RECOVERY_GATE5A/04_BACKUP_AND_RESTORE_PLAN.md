# Backup and Restore Plan

| Asset | Frequency | Retention | Restore test |
|---|---|---|---|
| Application PostgreSQL | Daily full; WAL if supported | 14 daily, 4 weekly | Monthly isolated restore |
| Keycloak PostgreSQL | Daily full | 14 daily, 4 weekly | Monthly isolated realm/login restore |
| Staging document volume | Daily encrypted snapshot | 14 daily, 4 weekly | Monthly checksum and download test |
| Staging configuration | Versioned templates plus encrypted secret backup | 30 days | Quarterly rebuild test |

Backups must be encrypted in transit and at rest, stored off-host, checksum-verified after creation, and inaccessible from the application containers. The backup owner, destination, RTO, and RPO are unresolved inputs and must be approved before deployment. Recommended starting targets are RTO 4 hours and RPO 24 hours.
