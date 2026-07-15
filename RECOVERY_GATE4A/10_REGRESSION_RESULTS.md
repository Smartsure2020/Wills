# Regression Results

Gate 3A regression targets:

- Local login works.
- Customers empty state works.
- Users shows `Juan-Paul Recovery`.
- Calculator loads.
- Templates empty state works.
- Flows empty state works.
- Executor empty state works.
- Keycloak admin console works.
- All six containers remain healthy.
- No historical or production endpoint is contacted.

Gate 4A evidence:

- Focused recovery/security tests passed.
- Server build passed.
- Client `RECOVERY_LOCAL` build passed.
- Docker API and frontend images rebuilt.
- API and frontend containers were force-recreated from the rebuilt images.
- All six recovery containers are healthy.
- Authenticated API smoke passed with `juan-paul@recovery.local` and `manageAll=True`.
- Users API returned 1 seeded administrator.
- Customers API returned 0 records.
- Templates API returned the fresh template response.
- Flow API returned 0 open flows for type 1 and type 3.
- Unauthenticated protected API request returned `401`.
- External-isolation log scan returned 0 matches.
- Frontend security headers were served by the rebuilt frontend container.
- Human visible-browser acceptance from Gate 3A remains the browser-login proof. Gate 4A browser automation was not available in this session due a local Node runtime permission error, so visible login was not re-run by the agent.

Known limitation:

- Gate 4A did not perform public staging deployment.
- Gate 4A did not restore historical data.
