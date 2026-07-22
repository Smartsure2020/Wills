# Gate 5B2A -- API Endpoints

All endpoints require `[Authorize]`. Record-level authorization enforced via `CanAccessCustomerAsync`.

## Endpoints

### POST /api/will-intake -- CreateDraft

Creates a new customer record with IntakeStatus=Draft. Returns the new customer ID.

### GET /api/will-intake/{id} -- Get

Returns full intake record including NextOfKin, Wishes, and Relations. Record-level auth check.

### GET /api/will-intake -- List

Returns intake records scoped to the current user (AssignedTo/CreatedBy) unless the user has CanManageAll permission. Sensitive fields (IDNumber) are excluded from list results.

### PUT /api/will-intake/{id} -- UpdateDraft

Updates an existing Draft or ReadyForReview record. Runs ValidateDraft. Requires matching RowVersion (409 Conflict on mismatch). Wrapped in a transaction.

### POST /api/will-intake/{id}/validate -- ValidateForReview

Runs ValidateForSubmission. On success, transitions IntakeStatus to ReadyForReview. Requires matching RowVersion.

### POST /api/will-intake/{id}/submit -- Submit

Transitions IntakeStatus to Submitted. Runs ValidateForSubmission. Sets SubmittedAt and SubmittedBy. Requires matching RowVersion. Wrapped in a transaction.

### POST /api/will-intake/{id}/reopen -- Reopen

Transitions a Submitted record back to Draft. Clears SubmittedAt/SubmittedBy. Requires matching RowVersion.

## Error Handling

- 409 Conflict -- RowVersion mismatch (optimistic concurrency)
- 403 Forbidden -- record-level auth failure
- 400 Bad Request -- validation failures (returned as structured error list)
- 500 Internal Server Error -- no exception details leaked; `HttpContext.TraceIdentifier` returned instead
