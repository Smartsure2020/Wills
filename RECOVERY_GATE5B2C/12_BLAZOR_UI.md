# 12 — Blazor UI

## Route

`/estate/calculator` — `willapp-client-master/WillApp.Client/Pages/EstateCalculatorPage.razor(.cs)`.
Optional `?customerId=`/`?estateMatterId=` query parameters enable the "Save this calculation"
flow; the page works standalone (no parameters) for a pure Calculate-only session.

## Section order (mirrors the workbook's visual layout exactly)

1. Plan (dropdown: Coreplan / Feeplan Classic / Bronze / Silver / Gold / Platinum / Diamond / Unlimited)
2. Creditor advert
3. Late & Distribution advert
4. Master fee & estate value
5. Vehicles
6. Firearms
7. Property
8. Business
9. Provisions
10. Trust
11. Debt
12. Taxes (Estate Duty / CGT — labelled as manual estimates, not calculated by the tool)
13. EOP extenders
14. Life cover

Below the form: a results panel grouped exactly as the workbook groups them (Fees, Disbursements,
Cash Liability, Plan Comparison, Life Cover), each row labelled in plain English rather than a raw
cell reference.

## Client is presentation only

`EstateCalculatorPage.razor.cs` never computes a fee. Every "Calculate" click calls
`IEstateCalculatorRestService.Calculate(input)` and renders exactly what the server returns.
There is no client-side arithmetic on any fee, disbursement, liability, or plan-comparison value.

## Quirks visible in the UI, correctly handled

- **Unlimited plan MIB**: `FormatMib` renders the literal text "Unlimited" instead of the raw
  `9,000,000,000,000,000,000,000.00` when `Plan == PlanCode.Unlimited` — the number is still used
  correctly server-side for `J6` arithmetic, only the *display* is substituted (quirk Q4).
- **Medical Aid**: shown as its own row with a "(not included in total)" note; the Total Cash
  Liability and Life Cover Need figures rendered are exactly what the server returned, never
  re-summed client-side (quirk Q1).
- **ILB**: never rendered anywhere on the page (quirk Q13 / boundary #9).

## Legal/tax disclaimer

A disclaimer banner near the top of the page states the tool does not provide legal, financial, or
tax advice, and that Estate Duty/Capital Gains Tax are manual estimates the user must supply — see
`14_LEGAL_DISCLAIMER_BOUNDARY.md`.

## Client wiring added

- `Core/Models/EstateCalculatorModels.cs` — plain C# classes mirroring the server DTOs property-for-property.
- `Core/Http/IEstateCalculatorRestService.cs` — Refit interface (`Calculate`/`Save`/`Get`/`List`), same `NewtonsoftJsonContentSerializer` pattern as every other REST service.
- `Core/Http/RegisterHttpLayer.cs` — one new `AddRefitClient<IEstateCalculatorRestService>` block.
- `Layout/NavMenu.razor` — "Fees Calculator" nav link to `estate/calculator`.

## Verification

- `dotnet build WillApp.Client.csproj` — 0 errors (only pre-existing, unrelated warnings).
- HTTP-level acceptance against the built Docker image — see `19_BROWSER_ACCEPTANCE.md` for what
  was and wasn't verified, and why.
