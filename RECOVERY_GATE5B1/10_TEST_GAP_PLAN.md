# Test Gap Plan

No tests were added in Gate 5B1. The existing recovery/security tests are structural and authorization-focused; they do not prove management requirements.

| Test area | Required coverage | Current status |
|---|---|---|
| Mandatory customer fields | Every approved required field rejects missing/invalid values at client and server boundaries | Missing |
| SA ID and DOB | Valid/invalid SA ID format, date extraction, century rules, mismatch rejection, explicit override policy | Missing |
| Customer uniqueness | Email/ID uniqueness and normalization behavior | Missing |
| Repeatable children | Add, edit, remove, reorder, zero/many children and role-specific validation | Missing |
| Spouse/marital consistency | Married/spouse rules, non-married behavior, one/many spouse policy | Missing; management decision required |
| Next of kin | Required fields, relation role, cardinality and access | Missing |
| Wishes/donor | Choice exclusivity, consent semantics and persistence | Missing; decision/privacy required |
| Executor nomination | Elevate/Other semantics, name/relationship validation and persistence | Missing |
| Calculator formula parity | Every approved workbook formula and output scenario against server decimal rules engine | Missing |
| Calculator rounding | Conveyancing threshold boundaries, `ROUNDUP`, caps, negative/zero inputs and decimal precision | Missing |
| Calculator plan lookups | Every plan, MIB/ILB/EOP/GAP value, extenders and unknown-plan behavior | Missing |
| Calculator versioning | Tariff/formula/plan version attached to saved record; old output stable after new version | Missing |
| Trust formulas | Chosen trust approach, zero/negative term, discount-rate and horizon boundaries | Missing; decision required |
| Manual tax inputs | Estate Duty/CGT validation, labeling and disclaimer if manual remains | Missing; decision/legal required |
| Executor template seed | Exact 28-step order, title, explanatory text, source spelling record and template version | Missing |
| Checklist instances | Separate instance per estate/matter, duplicate/open rules and historical template attachment | Missing |
| Checklist states | ToDo/Done/NotApplicable and any approved InProgress transition rules | Missing |
| Checklist audit | Actor/timestamp for every transition, N/A reason, override reason and immutable history | Missing |
| Due dates | Trigger dates, 14/30/15/21-day rules, weekends/holidays if applicable, authorized override | Missing; legal/management required |
| Evidence/documents | Required evidence, upload/download authorization, retention and orphan handling | Partial existing document tests; management coverage missing |
| Cross-user authorization | Customer, spouse/child/next-of-kin, calculation, checklist, evidence and admin/manage-all paths | Existing structural tests; management scenarios missing |
| Management/admin access | Approved roles can seed/configure; ordinary users cannot alter tariffs/templates | Missing |
| Empty/failure states | Empty template/lookups, API failures, validation errors and partial-load behavior are visible | Partial page-level coverage only |

Tests should be added only with the approved behavior and should remain on .NET 8. Formula parity tests should be data-driven and preserve the workbook cell reference in each case.
