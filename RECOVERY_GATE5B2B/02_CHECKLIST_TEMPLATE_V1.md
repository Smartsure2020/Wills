# Gate 5B2B -- Checklist Template v1 (EXECUTOR_28)

Template code: `EXECUTOR_28`, version: `1` (`ExecutorChecklistTemplateV1Catalog.TemplateCode` /
`.TemplateVersion` in
`Will-Server-master/WillApp.Server/DataAccess/Recovery/ExecutorChecklistTemplateV1Catalog.cs`).

The 28 steps below are seeded verbatim from the approved management wording in the Gate 5B2B
brief. No spelling corrections were required beyond what the brief already specified as the
approved display text; the brief's own wording is treated as the source of record here, so display
text and "original management wording" are identical for v1.

| # | Action | Title | Note |
|---|---|---|---|
| 1 | Obtain | Copy of Death Certificate | |
| 2 | Register | The death | |
| 3 | Confirm | Signed Will on record | |
| 4 | Confirm | Appointment as Executor | |
| 5 | Close | Bank accounts | In deceased's name |
| 6 | Confirm | The value of the Estate | If above or below R250,000 |
| 7 | Register | The Deceased Estate | J94 Death Notice to the Master of the High Court within 14 days |
| 8 | Apply | For Letters of Executorship | To the Master of the High Court |
| 9 | Conduct | A Family meeting | |
| 10 | Receive | Letter of Executorship | From the Master of the High Court |
| 11 | Confirm | Open an Estate bank account | If the Estate has cash of more than R1,000 |
| 12 | Pay | Ongoing expenses and debts | |
| 13 | Report | The Estate to SARS | Submit tax returns and pay CGT |
| 14 | Collate | All relevant documents | Including agreements, certificates and court orders |
| 15 | Verify | All policies | Including funeral, life and investments |
| 16 | Advertise | The Estate | Section 29 advert in local newspaper and Government Gazette; potential creditors to register claims; management-supplied waiting period of 30 days |
| 17 | Check | SAPS | Criminal-record or related check; preserve as management wording pending clarification |
| 18 | Check | SAPS | Firearm-register or related check; preserve as management wording pending clarification |
| 19 | Check | Credit Bureau | |
| 20 | Check | NATIS | |
| 21 | Prepare | Liquidation and Distribution Account | Complete list of all assets and liabilities and names of beneficiaries |
| 22 | Lodge | Liquidation and Distribution Account with the Master | Master gives permission for account to be advertised; management-supplied waiting period of 15 days |
| 23 | Advertise | Liquidation and Distribution Account | Section 35 advert in local newspaper and Government Gazette; lie open for inspection at Magistrate's Court for management-supplied period of 21 days |
| 24 | Obtain | Release from SARS | Confirm all outstanding taxes have been paid |
| 25 | Pay | Creditors | |
| 26 | Charge | Executor Fee | Management-supplied maximum of 3.5% excluding VAT and 6% of income, rent or dividends collected |
| 27 | Pay | Heirs and Beneficiaries | Signed acquittance as verification |
| 28 | Apply | To the Master for discharge of duties | Master issues filing slip and discharge certificate |

Every row is seeded with `LegalReviewStatus = ManagementSuppliedUnverified` (see
`07_LEGAL_REVIEW_BOUNDARY.md`). Seeding is idempotent -- guarded on `(Code, Version)` existence
in `RecoveryDatabaseBootstrap.SeedChecklistTemplateV1Async` -- and there is no endpoint anywhere
in this gate that can edit or delete a `ChecklistTemplate`/`ChecklistTemplateItem` row, so a
template version becomes implicitly immutable the moment it is seeded. A future correction or
change to the checklist requires adding a new `(EXECUTOR_28, 2)` version row and template items;
`EstateMatterController.Create` always selects the highest non-retired version for the code, so
new Estate Matters automatically pick up a new version once one is added and the old version is
retired (`RetiredAt` set), while existing Estate Matters keep referencing the version they were
created against.
