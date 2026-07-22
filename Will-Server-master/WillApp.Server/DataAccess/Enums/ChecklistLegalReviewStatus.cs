namespace WillApp.Server.DataAccess.Enums;

// All Gate 5B2B v1 template rows are seeded as ManagementSuppliedUnverified: the day/rand/percentage
// figures in their notes are not independently verified legal facts (see LEGAL BOUNDARY in the gate brief).
public enum ChecklistLegalReviewStatus
{
    ManagementSuppliedUnverified = 0,
    LegalReviewPending = 1,
    LegalReviewed = 2
}
