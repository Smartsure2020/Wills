# Document Storage Staging Design

Historical AWS/S3 remains disabled. The staging adapter must use a dedicated local encrypted volume or an approved private object store with a staging-only endpoint and credentials injected at runtime. No frontend credential is permitted.

Before upload, validate authenticated record authorization, customer/flow ownership, extension/content type, and a conservative size limit. Generate a UUID-based object key; never trust the original filename as a path. Before download, repeat record authorization and return a stream only after the check. Add a malware-scanning integration point before marking the metadata available. Keep metadata in the application database and content private. Apply a short staging retention period and a scheduled cleanup job for orphaned/quarantined objects.

The current RecoveryStorageService intentionally returns storage-disabled responses. Implementing and testing the staging adapter is a pre-UAT blocker; no storage credentials or historical bucket is to be added in this gate.
