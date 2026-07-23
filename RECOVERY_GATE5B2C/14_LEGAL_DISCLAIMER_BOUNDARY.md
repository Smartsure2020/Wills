# 14 — Legal Disclaimer Boundary

## What this gate does not claim

Per non-negotiable boundary #12, nothing in this gate's UI, API responses, or documentation
claims to provide legal, financial, or tax advice. The calculator reproduces a management-supplied
Excel workbook's fee estimates — it is a calculation tool, not an advisory service.

## Where the disclaimer lives

`EstateCalculatorPage.razor` carries a disclaimer banner near the top of the page (mirroring the
`estate-legal-disclaimer` pattern already used on `EstateMatterDetailPage.razor` for the
management-workbook-parity checklist) stating plainly that:

- The tool does not provide legal, financial, or tax advice.
- Estate Duty and Capital Gains Tax are manual estimates the user must supply — the tool never
  calculates them (boundary #8, quirk/decision G).

## Estate Duty / CGT boundary, reiterated

No South African Estate Duty Act or Capital Gains Tax rule is implemented anywhere in this gate.
`CashLiabilityRules.EstateDuty`/`CapitalGainsTax` are plain mirrors of user-supplied numbers — see
`03_SEVEN_PARITY_DECISIONS.md` § G. This was a hard boundary from the gate prompt, not a scope
judgment call — implementing statutory tax calculation is explicitly out of scope for Gate 5B2C.

## No new legal-review status introduced

Unlike the executor checklist (Gate 5B2B), which tracks a per-item `LegalReviewStatus`, the fee
calculator ruleset uses `EstateCalculatorRulesetApprovalStatus.ManagementWorkbookParity` — it is
explicitly a workbook-parity artifact, not a legally-reviewed rule set. This status is visible in
the seeded `estate_calculator_ruleset.approval_status` column for any future audit.
