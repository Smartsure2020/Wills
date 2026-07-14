# Docker Preflight

## Git Baseline

- Branch: `recovery/gate-2-local-infrastructure`
- Baseline commit: `db4996aaa91d23a5b296f55859833653ccfeef3d`
- The client lock file was restored to the Gate 1 baseline before Gate 2 continued.
- `dotnet --version` from `willapp-client-master`: `8.0.422`

## Docker

| Check | Result |
| --- | --- |
| Docker CLI | `Docker version 29.6.1, build 8900f1d` |
| Docker Compose | `Docker Compose version v5.3.0` |
| Docker daemon | `29.6.1` |
| Docker Desktop | Required restart after laptop crash; daemon recovered successfully |

## Disk

| Drive | Free | Used |
| --- | ---: | ---: |
| `C:\` | 164031152128 bytes | 319003766784 bytes |
| `D:\` | 1252786176 bytes | 14495772672 bytes |

## Port Conflicts

Ports already in use before choosing recovery ports:

| Port | Process |
| ---: | --- |
| `3000` | PID `30400` |
| `5000` | PID `13664` |

Recovery stack avoids those ports.
