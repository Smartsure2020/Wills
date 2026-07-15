# Files Changed

Safe documentation added in Git:

- `RECOVERY_GATE2_5/00_GATE2_5_SUMMARY.md`
- `RECOVERY_GATE2_5/01_DOCKER_IMAGE_INVENTORY.md`
- `RECOVERY_GATE2_5/02_DOCKER_IMAGE_STATIC_REVIEW.md`
- `RECOVERY_GATE2_5/03_KEYCLOAK_EXPORT_REVIEW.md`
- `RECOVERY_GATE2_5/04_DATABASE_IDENTITY_CHECK.md`
- `RECOVERY_GATE2_5/05_DATABASE_BACKUP_VALIDATION.md`
- `RECOVERY_GATE2_5/06_LOGIN_RECOVERY_OPTIONS.md`
- `RECOVERY_GATE2_5/07_IDENTITY_MANAGER_REVIEW.md`
- `RECOVERY_GATE2_5/08_GATE3_RECOMMENDATION.md`
- `RECOVERY_GATE2_5/09_FILES_CHANGED.md`
- `RECOVERY_GATE2_5/10_COMMANDS_RUN.md`

External files created outside Git:

- `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\docker\elevate-protector-web-prod.tar`
- `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\docker\elevate-protector-coreapi-prod.tar`
- `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\docker\identity-manager-prod.tar`
- Extracted static image files under `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\metadata\image-files`

External files not committed:

- Docker image TAR archives.
- Keycloak realm export.
- Extracted image files.
- Database backups.
- Credentials.
- Customer data.

Safety cleanup:

A duplicate untracked realm export inside the repository was removed only after confirming it had the same SHA-256 and size as the external copy.
