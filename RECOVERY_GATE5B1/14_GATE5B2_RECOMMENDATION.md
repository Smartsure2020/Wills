# Gate 5B2 Recommendation

Recommendation: **do not begin broad implementation yet**. Gate 5B2 should be a controlled implementation gate with explicitly approved slices.

Recommended order:

1. Record management decisions MDR-01 through MDR-14 and legal/compliance confirmations for ID/DOB, POPIA, donor/wishes data, fees, thresholds and waiting periods.
2. Approve the canonical customer/person/relationship model, including spouse, children, next of kin, executor nomination, language, initial, maiden name, role cardinality and edit behavior.
3. Implement schema/API/server-validation foundations and tests for the approved customer slice while preserving Gate 4B authorization.
4. Implement the versioned 28-step executor template, per-estate/matter instance model, status transitions, due dates, evidence and audit history.
5. Implement the calculator as a server-side decimal, versioned rules engine only after the workbook contradictions are resolved. Add formula-parity and boundary tests before UI parity work.
6. Add approved lookup, tariff, plan, template and document-requirement seeds as versioned data, not ad hoc recovery bootstrap rows.
7. Re-run security, cross-user authorization, privacy and empty/failure-state tests before any staging deployment decision.

Gate 5B2 must exclude historical-data recovery, AWS/S3, production email, identity-manager restoration, package upgrades, and broader hardening unless separately authorized. This recommendation does not authorize code changes. STOP pending approval.
