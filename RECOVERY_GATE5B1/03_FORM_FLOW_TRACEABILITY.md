# Form Flow Traceability

Management order from `Database - Required Fields & Flow.xlsx!Sheet1`:

1. Personal
2. Other detail
3. Next of kin
4. Family/spouse
5. Children
6. Wishes
7. Organ donor
8. Executor nomination
9. Minor children

Current order in `willapp-client-master/WillApp.Client/Pages/CustomerAddPage.razor`:

- Responsible broker
- Personal and identity fields, including title, first name, last name, email, ID number, contact number and country
- Other detail fields, including smoker, education, occupation, monthly income and marital status
- One generic Wishes dropdown and date of birth
- One or more generic Family Member relation blocks
- Submit

| Flow requirement | Current evidence | Status | Audit finding |
|---|---|---|---|
| Required section order | Current UI interleaves wishes and DOB before generic family members; organ donor, executor nomination and minor children are absent | Missing/Partial | Does not follow management order. No redesign in this gate. |
| Draft persistence | `CustomerAddPage` keeps `CustomerAddRequest` in memory and posts only on submit | Missing | Browser refresh loses the draft; no draft entity/API. |
| Add multiple children | `Request.Relations.Add(new())` supports multiple generic relations | Partial | Repeatability exists, but no child-specific fields or role rules. |
| Edit submitted information | Profile displays data; no customer update endpoint/form was found | Missing | Only broker assignment and flow/document actions are editable. |
| Review before submit | `EditForm` submits directly through `OnValidSubmit` | Missing | No review/confirmation stage. |
| Relationship consistency | Generic `RelationTypeId`; no spouse/child/next-of-kin cardinality or consistency rules | Missing | Relation type seed and semantics are absent. |
| Spouse rules based on marital status | Marital status is collected but not used to condition or validate relations | Missing | No married/spouse requirement or non-married exclusion. |
| SA ID/DOB consistency | `OnIDNumberComplete` derives DOB with `ExtractDateOfBirth`; user can bind date separately; server accepts both without comparison | Partial | Need authoritative SA validation and server-side consistency decision. |
| Server-side validation | Server `CustomerAddRequest` has no data annotations or business validator; command skips blank relations | Missing | Client validation is not a sufficient boundary. |
| Error and empty states | Pages have loading/error empty states, but customer form catches initialization and submit exceptions silently | Partial | Lookup failure and submit failure can fail without a user-visible reason. |
| POPIA minimisation | ID, DOB, income, wishes and donor fields are persisted/exposed in customer DTOs; record-level auth exists | Partial | Need field necessity, role minimisation, retention/deletion, export and logging decisions. |

The form is therefore a direct-create scaffold, not a management-compliant estate-information workflow. No form behavior was modified.
