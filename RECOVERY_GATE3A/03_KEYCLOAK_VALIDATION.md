# Keycloak Validation

Local realm: `elevate-protector`
Local client: `elevate-web`
Local user: `juan-paul`

Realm import:

- Imported from adjusted local copy: `C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\keycloak\elevate-protector-realm-local-gate3a.json`
- Original asset was not modified.
- Historical Keycloak was not contacted or modified.

Local admin user:

- Keycloak subject: `1d8a851c-7f1d-4c05-a9aa-0cffb0df53e9`
- Enabled: true
- Email verified: true
- Required actions: none

Token/API smoke:

- Issuer: `http://localhost:8081/realms/elevate-protector`
- Authorized party: `elevate-web`
- Subject mapped to application account id: `1d8a851c-7f1d-4c05-a9aa-0cffb0df53e9`
- `/api/Account/current` returned `juan-paul@recovery.local` with `manageAll=True`.

