# Record-Level Authorization

Implemented service:

- `IRecordAuthorizationService`
- `RecordAuthorizationService`

Authorization rules:

- Deny when no current account id exists.
- Active manage-all account can access protected records.
- Customer access: assigned user, creator, or manage-all.
- Document access: document creator, owning customer access, or manage-all.
- Flow control access: assigned user, creator, owning customer access, or manage-all.
- Flow item access: inherited from flow control and customer.

Controller guards added:

- Customer detail.
- Customer documents.
- Customer calculations read/write.
- Customer assignment, manage-all only.
- Document upload.
- Document download.
- Document delete.
- Document move.
- Flow by customer.
- One flow.
- Flow create.
- Flow control create.
- Flow stage update.
- Legacy flow update controller.

Expected behavior:

- Unauthenticated requests still receive `401` from bearer authentication.
- Authenticated users without record access receive `403`.
- Missing records can still return `404` where the controller reaches the fetch path.
- Frontend hiding is not trusted as an authorization boundary.

Remaining follow-up:

- Account create/update/list role enforcement.
- Customer search ownership filter confirmation.
- Template management role enforcement.
- `FlowItemDocuments` ownership guard.
- Legacy `Flow` list path ownership alignment.
