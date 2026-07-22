# Gate 5B2B -- Legal Review Boundary

## Management-supplied, not independently verified

The following figures appear only as free-text notes on template steps (never as computed
values, never as a blocking rule):

- 14 days (step 7, J94 Death Notice)
- 30 days (step 16, Section 29 advert waiting period)
- 15 days (step 22, L&D Account lodging waiting period)
- 21 days (step 23, Section 35 advert inspection period)
- R1,000 threshold (step 11, Estate bank account)
- R250,000 threshold (step 6, Estate value)
- 3.5% executor fee (step 26, excluding VAT)
- 6% income/rent/dividend fee (step 26)

Every seeded `ChecklistTemplateItem` row is stored with
`LegalReviewStatus = ChecklistLegalReviewStatus.ManagementSuppliedUnverified`. The template row
itself carries `ApprovalStatus = ChecklistTemplateApprovalStatus.ManagementSupplied`.

## What this gate does NOT do

- **No automatic statutory deadline calculation.** `StatusDate`/`EffectiveDate` are recorded
  exactly as entered by the user; nothing derives a due date from the day-count notes above.
- **No blocking of progression based on these periods.** A user can mark any step Done or Not
  Applicable regardless of elapsed time since a previous step.
- **No executor-fee calculation.** The 3.5%/6% figures are inert text on step 26; no code
  multiplies them against any estate value.
- **No estate-fee calculator** of any kind exists in this gate.
- **No claim of legal authority.** `EstateMatterResponse.LegalReviewDisclaimer` is a fixed string
  returned with every matter detail response and rendered persistently in the UI
  (`estate-legal-disclaimer`):

  > "Timeframes, thresholds and fee percentages shown here are management-supplied and have not
  > been independently verified as legal advice. No statutory deadlines or executor fees are
  > calculated by this system."

## SAPS steps (17 and 18)

Both "Check -- SAPS" steps are preserved with the brief's original wording ("Criminal-record or
related check" / "Firearm-register or related check ... preserve as management wording pending
clarification") rather than guessed or normalized, since the brief explicitly flagged this
wording as pending clarification rather than settled.
