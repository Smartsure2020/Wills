namespace WillApp.Server.DataAccess.Entities;

public sealed class Flow
{
    public int Id { get; set; }
    public int FlowTypeId { get; set; }
    public int CustomerId { get; set; }

    public string? ClientConfirmId { get; set; }
    public DateTime? ClientConfirmDate { get; set; }

    public string? ReceivedId { get; set; }
    public DateTime? ReceivedDate { get; set; }

    public string? DraftSentId { get; set; }
    public DateTime? DraftSentDate { get; set; }

    public string? DraftConfirmId { get; set; }
    public DateTime? DraftConfirmDate { get; set; }

    public string? FinalSentId { get; set; }
    public DateTime? FinalSentDate { get; set; }

    public string? FinalConfirmId { get; set; }
    public DateTime? FinalConfirmDate { get; set; }

    public string? SignedId { get; set; }
    public DateTime? SignedDate { get; set; }

    public string? VerifiedId { get; set; }
    public DateTime? VerifiedDate { get; set; }

    public string? FinalVerifiedId { get; set; }
    public DateTime? FinalVerifiedDate { get; set; }

    public DateTime DateCreated { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    public Account Account { get; set; }
    public Customer Customer { get; set; }
    public FlowType FlowType { get; set; }
}