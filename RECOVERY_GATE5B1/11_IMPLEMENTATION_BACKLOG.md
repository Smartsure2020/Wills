# Implementation Backlog

This is an implementation-ready backlog, not authorization to execute it. Relative complexity is indicative only.

## A. Confirmed and safe to implement after Gate 5B1 approval

| Order | Item | Complexity | Schema migration | Backfill |
|---:|---|---|---|---|
| A1 | Add server-side validation framework for approved customer DTOs and lookup existence | Medium | No/possibly constraints | No |
| A2 | Add explicit customer edit/read model path with record authorization and field-minimum projections | Medium | No initially | No |
| A3 | Add approved child/relation repeatable persistence with role codes, preserving generic relation compatibility | Large | Yes | Mapping/backfill only after role mapping approved |
| A4 | Add versioned executor checklist template and exact 28 ordered steps, preserving source notes | Medium | Yes | No historical checklist rows currently proven |
| A5 | Add checklist instance model linked to approved estate/matter identity and template version | Large | Yes | Only if existing flow rows receive an approved mapping |
| A6 | Add state transition persistence with actor/timestamp and approved N/A reason | Medium | Yes | Existing `Applicable`/`Checked*` mapping requires review |
| A7 | Add due-date calculation service behind effective-dated rule data | Medium | Yes | No |
| A8 | Add data-driven tests for approved fields, flows, status transitions, due dates and authorization | Medium | No | No |

## B. Requires management decision

| Order | Item | Complexity | Schema migration | Backfill |
|---:|---|---|---|---|
| B1 | Wishes representation and Burial/Cremation/Living Will/Memorial exclusivity | Medium/Large | Likely | Existing `wishes_id` mapping only after decision |
| B2 | Spouse, child, next-of-kin and executor role/cardinality model | Large | Yes | Mapping required if existing relations are retained |
| B3 | Executor Elevate/Other semantics and alternate executor support | Medium | Likely | No |
| B4 | Whether `InProgress` is a valid checklist state | Small | Maybe | No |
| B5 | Calculator authoritative sections, manual tax inputs and estimate disclaimer wording | Medium | No initially | No |
| B6 | Trust approach, Medical Aid inclusion, EOP Classic amount and all workbook contradictions | Large | No initially | No |
| B7 | Current authoritative tariff/plan values and owner/effective date | Medium | Yes | No |
| B8 | Separate estate/matter concept versus one estate per customer | Large | Yes | Required if existing customer flows are remapped |

## C. Requires legal/compliance confirmation

| Order | Item | Complexity | Schema migration | Backfill |
|---:|---|---|---|---|
| C1 | SA ID/DOB validation and retention | Medium | Maybe | No |
| C2 | POPIA necessity, access roles, masking/encryption, retention, deletion and export | Large | Maybe | Potentially subject to approved policy |
| C3 | Organ-donor and wishes sensitivity/consent treatment | Medium | Maybe | No |
| C4 | 14/30/15/21-day timings and R1,000/R250,000 thresholds | Medium | Yes for effective-dated rules | No |
| C5 | 3.5%/6% executor fee rules and VAT/tax treatment | Medium | Yes for ruleset | No |
| C6 | Evidence/document retention and legal sufficiency | Medium | Maybe | No |

## D. Requires infrastructure/integration

| Order | Item | Complexity | Schema migration | Backfill |
|---:|---|---|---|---|
| D1 | Staging-only document storage adapter and malware/retention controls | Large | No/metadata only | No |
| D2 | Approved secret, backup, monitoring and private VM configuration | Medium | No | No |
| D3 | Production identity-manager, AWS/S3 and production email | Out of scope for this gate | N/A | N/A |

## E. Already implemented and regression-only

| Item | Evidence |
|---|---|
| .NET 8 baseline | Existing Gate 4B tests/builds and project targets |
| JWT issuer/audience/signature/lifetime checks | `RecoveryGate4ASecurityTests` |
| Customer/flow/document record authorization | `RecordAuthorizationService` and Gate 4A/4B tests |
| Local recovery isolation | Gate 4B documentation and recovery Compose |
| Empty/loading/error states for recovered list pages | `RecoveryGate3ATests` and current UI |

Do not package schema migrations or data backfills into the audit commit. Each migration needs a separate reviewed change, mapping evidence, rollback plan, and approval.
