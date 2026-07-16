# Security and Privacy Review

Gate 4A/4B authorization findings remain intact. This audit identifies data-design and minimisation work; it does not authorize weakening record-level authorization.

| Data area | Necessity assessment | Current storage/at rest | API exposure | Access/authorization | Logs/exports/retention/deletion | Audit conclusion |
|---|---|---|---|---|---|---|
| ID number | Likely necessary for identity/will process, subject to management/legal confirmation | Plain database column; no field encryption evidence | Included in customer DTO/detail response | Authenticated customer record scope; no field-level restriction | No dedicated retention/deletion/export policy found | High sensitivity; define role minimisation, masking, retention and audit access. |
| Date of birth | Likely needed for identity validation; confirm | Plain database column | Customer DTO/detail response | Customer record scope | No dedicated policy found | High sensitivity; derive/validate once, do not expose unnecessarily. |
| Income | Calculator/business requirement appears to need it; confirm necessity and period | Plain decimal column | Customer DTO/detail response | Customer record scope | No dedicated policy found | Sensitive financial data; restrict roles and logs/exports. |
| Spouse/children/next of kin | Operationally relevant but only confirmed fields should be collected | Generic relation table, plain columns | Nested in customer DTO/detail response | Customer record scope | No role-specific retention/deletion | Separate role model and minimised fields required. |
| Organ donor status | Sensitive health/consent-adjacent data; necessity and consent wording require confirmation | Plain booleans | Included in DTOs; current form does not visibly collect them | Customer record scope | No field-specific access/log policy | Do not add UI until privacy and consent decision is recorded. |
| Wishes | Personal/death-preference information | Single plain lookup FK/description | Included in DTO/detail response | Customer record scope | No field-specific policy | Resolve structure and access minimisation before implementation. |
| Executor details | Necessary only if nomination workflow is approved | Not currently stored | Not exposed | Existing relation authorization would apply if added | No policy | Add only with approved model, retention and role rules. |
| Legal documents/evidence | Required for checklist evidence | Document metadata and storage service; recovery storage disabled | Authorized document routes | Gate 4B record-level chain checks | No full retention/deletion/audit event model found | Keep storage disabled in recovery; staging storage design needs separate approval. |

## Current controls observed

- Customer, flow, document and template routes use authentication; record authorization checks assigned/created/manage-all relationships.
- Recovery explicitly prevents AWS S3 use and identity-manager use; production email is not reconnected.
- Recovery tests cover JWT issuer/audience/signature/lifetime, CORS boundary, record authorization and document chain checks.
- Global exception handling uses request IDs and a generic error message rather than exception text.

## Gaps to resolve before implementation

- No field-level encryption or masking design for ID numbers, DOB, income, donor status or wishes.
- No explicit retention, deletion, export, correction, consent, or audit-event policy for the new sensitive fields.
- DTOs expose sensitive values to any caller who passes record authorization; management must define role restrictions and minimum necessary projections.
- No audit trail for field changes or checklist status changes.
- No evidence that logs, generated documents, backups, or Mailpit messages are scrubbed of sensitive values.

Required principle: extend the existing record-level authorization and narrow data exposure where management/privacy decisions require it; do not replace it with weaker checks.
