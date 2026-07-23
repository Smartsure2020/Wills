namespace WillApp.Server.DataAccess.Recovery;

// Gate 5B2AB.2 version-2 executor checklist template. Version 1 was found to have stale item-5
// note wording ("In deceased's name") baked into already-instantiated live database rows, seeded
// before the source-level wording correction landed. Because at least one Estate Matter
// references version 1 (ChecklistTemplateGuard treats any instantiated template as immutable),
// the fix is a new version rather than an in-place edit of version 1's rows. The 28 steps and
// wording below are identical to the corrected wording already locked in
// ExecutorChecklistTemplateV1Catalog's source (and pinned by
// RecoveryGate5B2BTests.ChecklistTemplateSeedNotesMatchApprovedPromptWording) -- version 2 exists
// to get that already-correct wording into newly-created checklist instances, not to change the
// approved wording again. See RECOVERY_GATE5B2AB2/01_TEMPLATE_VERSION_2.md.
public static class ExecutorChecklistTemplateV2Catalog
{
    public const string TemplateCode = ExecutorChecklistTemplateV1Catalog.TemplateCode;
    public const int TemplateVersion = 2;
    public const string TemplateTitle = "Executor Administration Checklist (v2)";

    public static IReadOnlyList<ExecutorChecklistStepSeed> Steps { get; } =
    [
        new(1, "Obtain", "Copy of Death Certificate", null),
        new(2, "Register", "The death", null),
        new(3, "Confirm", "Signed Will on record", null),
        new(4, "Confirm", "Appointment as Executor", null),
        new(5, "Close", "Bank accounts", "In the deceased's name"),
        new(6, "Confirm", "The value of the Estate", "If above or below R250,000"),
        new(7, "Register", "The Deceased Estate", "J94 Death Notice to the Master of the High Court within 14 days"),
        new(8, "Apply", "For Letters of Executorship", "To the Master of the High Court"),
        new(9, "Conduct", "A Family meeting", null),
        new(10, "Receive", "Letter of Executorship", "From the Master of the High Court"),
        new(11, "Confirm", "Open an Estate bank account", "If the Estate has cash of more than R1,000"),
        new(12, "Pay", "Ongoing expenses and debts", null),
        new(13, "Report", "The Estate to SARS", "Submit tax returns and pay CGT"),
        new(14, "Collate", "All relevant documents", "Including agreements, certificates and court orders"),
        new(15, "Verify", "All policies", "Including funeral, life and investments"),
        new(16, "Advertise", "The Estate", "Section 29 advert in the local newspaper and Government Gazette; potential creditors register claims; management-supplied waiting period of 30 days"),
        new(17, "Check", "SAPS", "Criminal-record or related check, as described in the management workbook"),
        new(18, "Check", "SAPS", "Firearm-register or related check, as described in the management workbook"),
        new(19, "Check", "Credit Bureau", null),
        new(20, "Check", "NATIS", null),
        new(21, "Prepare", "Liquidation and Distribution Account", "Complete list of all assets, liabilities and beneficiaries"),
        new(22, "Lodge", "Liquidation and Distribution Account with the Master", "Master gives permission for the account to be advertised; management-supplied waiting period of 15 days"),
        new(23, "Advertise", "Liquidation and Distribution Account", "Section 35 advert in the local newspaper and Government Gazette; lie open for inspection at the Magistrate's Court for management-supplied period of 21 days"),
        new(24, "Obtain", "Release from SARS", "Confirm all outstanding taxes have been paid"),
        new(25, "Pay", "Creditors", null),
        new(26, "Charge", "Executor Fee", "Management-supplied maximum of 3.5% excluding VAT and 6% of income, rent or dividends collected"),
        new(27, "Pay", "Heirs and Beneficiaries", "Signed acquittance as verification"),
        new(28, "Apply", "To the Master for discharge of duties", "Master issues a filing slip and discharge certificate")
    ];
}
