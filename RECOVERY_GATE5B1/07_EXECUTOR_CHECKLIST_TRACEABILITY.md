# Executor Checklist Traceability

Source: `Executor Checklist - To wind up an Estate.xlsx`, `Master` and `Summary` sheets.

Current generic capability codes:

- `T`: no management template or seeded `FlowType/FlowControlItem` record was found in recovery bootstrap; generic `FlowControlItem` is the available scaffold.
- `U`: `Pages/ExecutorFlow.razor` and `Components/ExecutorFlowItem.razor` can display a seeded label/description, expose Done and N/A actions, and expose document upload/download.
- `P`: `FlowItem` persists `Applicable`, `CheckedDate`, `CheckedBy`, and `OrderBy`.
- `A`: `FlowControl.AssignedTo` and `CreatedBy` persist assignment/creation actor.
- `C`: completion timestamp/actor exist only when a step is marked done; no status history exists.
- `N`: `Applicable=false` is the current N/A representation, with no N/A reason.
- `X`: no notes field.
- `D`: `FlowItemDocument` links evidence documents, subject to Gate 4B record authorization and recovery storage restrictions.
- `H`: no audit trail of every status transition.
- `Z`: record authorization exists through `RecordAuthorizationService` and controller checks.

All 28 business steps are `Scaffold only`: the generic flow machinery could render them if seeded, but no management step record, explanatory metadata, due-date rule, notes, N/A reason, status history, or per-estate checklist template was found in the fresh recovery bootstrap.

| # | Workbook action | Workbook title / explanatory text | Timing or threshold | Template | UI | Persistence | Assigned user | Completion date/actor | N/A | Notes | Evidence | Audit trail | Authorization | Implementation status |
|---:|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Obtain | Copy of Death Certificate | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 2 | Register | The death | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 3 | Confirm | Signed Will on record | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 4 | Confirm | Appointment as Executor | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 5 | Close | Bank accounts; explanatory note: in Deceased's name | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 6 | Confirm | The value of the Estate; note: if above or below R250,000 | Estate value threshold R250,000; management/legal confirmation required | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 7 | Register | The Deceased Estate; note: J94 Death Notice to the Master of the High Court | Within 14 days; management/legal confirmation required | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 8 | Apply | For Letters of Executorship; note: to the Master of the High Court | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 9 | Conduct | A Family meeting | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 10 | Receive | Letter of Executorship; note: from the Master of the High Court | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 11 | Confirm | Open an Estate bank account; note: if the Estate has cash of more than R1,000 | Cash threshold R1,000; management/legal confirmation required | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 12 | Pay | Ongoing expenses & debts | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 13 | Report | The Estate to SARS; notes: submit tax returns, pay CGT | Legal/tax confirmation required | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 14 | Collate | All relevant documents; notes: agreements, certificates, court orders | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 15 | Verify | All policies; notes: funeral, life, investments | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 16 | Advertise | The Estate; notes: Section 29, local newspaper and Government Gazette, potential creditors register claims | 30-day waiting period; management/legal confirmation required | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 17 | Check | SAPS Criminal Record | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 18 | Check | SAPS Firearm Licence Register | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 19 | Check | Credit Bureau | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 20 | Check | NATIS Vehicles owned | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 21 | Prepare | Liquidation & Distribution (L&D) Account; notes: complete list of assets/liabilities and beneficiaries | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 22 | Lodge | L&D Accounts with the Master; note: Master gives permission to advertise | 15-day waiting note; management/legal confirmation required | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 23 | Advertise | L&D Account; notes: Section 35, local newspaper and Government Gazette, inspection at Magistrates Court | 21-day inspection period; management/legal confirmation required | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 24 | Obtain | Release from SARS; note: confirm all outstanding taxes paid | Legal/tax confirmation required | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 25 | Pay | Creditors | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 26 | Charge | Executor Fee; notes: maximum 3.5% excluding VAT; 6% of income, rent and dividends collected | Management/legal confirmation required | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 27 | Pay | Heirs & Beneficiaries; note: signed acquittance as verification | Evidence requirement requires decision | T | U | P | A | C | N | X | D | H | Z | Scaffold only |
| 28 | Apply | To the Master for discharge of duties; notes: filing slip and discharge certificate | None stated | T | U | P | A | C | N | X | D | H | Z | Scaffold only |

## Separate checklist instance per estate

The current `AddFlowCommand` creates a `FlowControl` linked to `CustomerId` and clones whatever `FlowControlItem` rows exist for the requested flow type. It blocks another open flow for the same customer and flow type. This is a generic per-customer flow instance, not a separate estate/matter entity with an immutable checklist-template version. A separate checklist per estate is therefore **not proven**. It requires an estate/matter identity or an explicitly approved customer-to-estate cardinality, versioned template reference, and instance-level authorization.

## Status persistence conclusion

The current model can represent a checked item, an applicable flag, assignment, and attached documents. It cannot represent a management-complete status history, due date, notes, N/A reason, override reason, or actor/time for every transition. The route does not enforce sequence or due dates.
