# Customer Form UX

The form remains a direct customer-create form. This gate improves operability only; it does not make the form management-compliant.

Implemented:

- Readable grouped sections for customer details, personal details, other details and family members.
- Per-lookup loading, loaded, empty, error and retry states.
- No invalid default country or relation ID.
- Visible field labels, validation messages, high-contrast native controls and responsive layout.
- Add and remove multiple generic family-member cards.
- Confirmation before removing a populated family-member card.
- Submit guard and `Saving...` feedback.
- User-visible error toast on lookup or submit failure.
- A visible note that the Wishes field is a temporary placeholder pending management decision.

Not implemented by design:

- Draft persistence, review-before-submit, edit-after-submit, spouse cardinality, child-specific semantics, minor-child fields, wishes semantics, organ donation, executor nomination, SA ID/DOB business rules or management section completion.

The form still requires the approved Gate 5B2 requirements and legal/privacy decisions before it can be treated as a production business workflow.
