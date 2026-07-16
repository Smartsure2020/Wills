# Ubuntu VM Planning Baseline

The preferred future target is an internally hosted, company-controlled Ubuntu 24.04 LTS virtual machine. This is a planning assumption only; no VM has been provisioned or contacted in this gate.

| Planning item | Baseline | Decision status |
|---|---|---|
| Operating system | Ubuntu 24.04 LTS | Planning baseline; IT confirmation pending |
| CPU | 4 vCPU | Planning baseline; final allocation unresolved |
| Memory | 8 GB RAM | Planning baseline; final allocation unresolved |
| Storage | Approximately 120 GB | Planning baseline; final allocation, encryption, and backup location unresolved |
| IP address | Private address | UNRESOLVED |
| Hostname | Company-controlled hostname | UNRESOLVED |
| DNS | Private DNS record | UNRESOLVED; no record created |
| Firewall | Company-approved inbound and egress rules | UNRESOLVED |
| VPN/access path | Company VPN or equivalent private access control | UNRESOLVED |
| Backup location | Approved encrypted off-host destination | UNRESOLVED |
| Administrator details | Named IT and staging administrators | UNRESOLVED |

The package is designed to be adapted after IT supplies the unresolved values. Do not replace placeholders with production or historical values. Do not deploy to the local workstation, an external VPS, AWS, or any remote server as part of this gate.

The proposed service shape retains Mailpit and a staging-only local document volume. Historical PostgreSQL, historical Keycloak, identity-manager, AWS/S3, SES, and production email remain disconnected.
