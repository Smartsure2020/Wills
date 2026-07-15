# Keycloak Admin Access

Problem:

- The local `elevate-protector` application realm worked for application authentication.
- The master-realm administrator console could not be accessed with the documented `recovery-admin` credentials.
- Keycloak logs showed `invalid_user_credentials` for `recovery-admin` in the master realm.

Cause:

- `recovery-admin` already existed in the persisted local Keycloak database.
- `KC_BOOTSTRAP_ADMIN_PASSWORD` is only used during bootstrap/creation and did not update the existing user's stored password.

Repair:

- Stopped only the local Keycloak container.
- Used Keycloak's supported `bootstrap-admin user` command to create a temporary local master administrator.
- Restarted local Keycloak.
- Used the temporary administrator through the local admin API to reset `recovery-admin` from the ignored `.env.recovery.local` password.
- Removed the temporary administrator.

Validation:

- `recovery-admin` can obtain a master-realm admin token.
- Master admin API accepts that token.
- `http://localhost:8081/admin/master/console/` returns HTTP 200.
- The `elevate-protector` realm was preserved.
- The `juan-paul` application user was preserved.
- The preserved application subject/account id remains `1d8a851c-7f1d-4c05-a9aa-0cffb0df53e9`.

Identity distinction:

- Keycloak master-realm administrator: `recovery-admin`
- Elevate Protector application user: `juan-paul`

No passwords, cookies, or tokens are recorded here.
