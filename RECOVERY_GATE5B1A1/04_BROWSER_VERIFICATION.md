# Browser Verification

## Error Handling Improvements

1. **Visible error banner**: A `submit-error-banner` div with `role="alert"` appears above the form actions when submission fails. Persists until next submission attempt.

2. **Status-specific messages**:
   - HTTP 400 → "One or more values could not be validated. Please check your selections and try again." (Warning toast)
   - HTTP 500 or exception → "Unable to create customer at this time. Please try again or contact support if the problem continues." (Error toast)
   - HTTP 200 → "Customer created successfully" (Success toast), then navigates to customer profile

3. **Value retention**: Form values remain intact after failure. Only clears on successful creation (by navigating away).

4. **Double-click prevention**: `IsSubmitting` flag disables the submit button and shows "Saving..." text. Loading panel also shown.

5. **No exception exposure**: Client code never reads or displays raw exception text, stack traces, or database error details.

## Human Verification Checklist (completed 2026-07-21)

- [x] Login succeeds
- [x] Synthetic customer can be submitted
- [x] No HTTP 500 occurs
- [x] Success toast displays
- [x] Created customer appears in customer list
- [x] Family member persists
- [x] Opening the customer shows the saved values
- [x] No blocking console error occurs
- [x] Network requests remain localhost-only

## API Smoke Test (completed 2026-07-21)

- [x] Keycloak token grant via password flow (client: `elevate-web`, realm: `elevate-protector`)
- [x] `GET /api/Data/Countries` → 200, returns `9001 South Africa (Recovery demo only)`
- [x] `GET /api/Data/MaritalStatuses` → 200, returns 4 recovery demo statuses (9011-9014)
- [x] `GET /api/Data/Wishes` → 200, returns `9031 Not specified - pending management decision`
- [x] `GET /api/Data/RelationTypes` → 200, returns 4 recovery demo types (9021-9024)
- [x] `POST /api/Customer/Add` with empty body → 400 (validation working, not 500)
- [x] `POST /api/Customer/Add` with valid payload → 200, returned customer ID 4
- [x] Expired token → 401 (auth enforcement verified)

## Deferred Finding

- **Container network isolation**: `docker exec willapp-recovery-api-1 curl https://google.com` succeeds (301). The API container is not isolated from the internet. No code attempts external connections (AWS keys empty, no production email), but `internal: true` should be added to the Docker network in a future gate.
