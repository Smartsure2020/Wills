# Browser Acceptance

## Verified

- The visible browser target was `http://localhost:5080`.
- The local Keycloak realm and local application were the only identity/application targets observed.
- The customer-add shell and local static assets loaded.
- The final frontend image contains the external `menu.js` asset and the recovery CSP contains `frame-src 'self' http://localhost:8081`.
- No external network request was observed by the isolated harness.

## Not claimed

The automated visible-browser session did not complete a real local login and did not reach the authenticated customer form assertions within the bounded run. Therefore this gate does not claim browser-level lookup selection, family-card interaction or responsive acceptance as independently verified here. The authenticated API smoke and source-level focused tests passed.

The browser limitation does not authorize bypassing authentication or weakening CSP. A later verification run should use the normal application login flow and record the successful authenticated page assertions before Gate 5B1A is called fully browser-closed.
