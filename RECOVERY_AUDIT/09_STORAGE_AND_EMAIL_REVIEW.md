# Storage And Email Review

## S3 Findings

| Topic | Finding |
| --- | --- |
| Bucket | Hardcoded to `elevateyou` in upload/download paths |
| Region | Service uses `RegionEndpoint.AFSouth1` |
| Credentials | Explicit access key and secret passed into `BasicAWSCredentials` |
| Object naming | `Guid` plus original document name |
| Privacy | `S3CannedACL.NoACL`; bucket policy/encryption unknown |
| File validation | No strong size/type/malware validation observed in controller |
| Download validation | Download by `documentId`; ownership not visible |
| Encryption | Not configured in code; bucket policy unknown |
| Versioning/deletion | No S3 versioning or deletion behavior confirmed |
| Orphan risk | DB transaction and S3 write are coupled imperfectly; orphan handling absent |
| Logging | Access logging not configured in code |

Recommendation: use AWS SDK credential provider chain or workload identity, configure bucket/region via environment, enforce file size/type validation, add malware scanning hook, and add ownership checks before download/upload/delete.

## Email Findings

| Topic | Finding |
| --- | --- |
| SMTP host | `email-smtp.eu-north-1.amazonaws.com` |
| Port/security | Port 587 with StartTLS |
| Queue table | EF model has `mail`; SQL does not create it |
| Retry behavior | None confirmed |
| Failure behavior | `EmailService` logs critical and swallows exception |
| Deletion risk | `SendMailsRoutine` removes mail after `SendAsync` even if send failed internally |
| Idempotency | No idempotency key or duplicate-send guard observed |
| Dead letter | None observed |
| Local dev mail capture | None observed |

Minimum remedy: make send success/failure explicit, retain failed messages with retry count, add dead-letter state, and use a local capture tool such as Mailpit in disposable environments.

