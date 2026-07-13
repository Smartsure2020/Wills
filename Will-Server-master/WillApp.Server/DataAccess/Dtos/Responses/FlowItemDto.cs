namespace WillApp.Server.DataAccess.Dtos;

public sealed class FlowItemDto
{
    public int Id { get; set; }
    public int FlowTypeId { get; set; }
    public string FlowType { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string Customer { get; set; } = string.Empty;

    public string? ClientConfirmId { get; set; }
    public string? ClientConfirmName { get; set; }
    public DateTime? ClientConfirmDate { get; set; }

    public string? ReceivedId { get; set; }
    public string? ReceivedName { get; set; }
    public DateTime? ReceivedDate { get; set; }

    public string? DraftSentId { get; set; }
    public string? DraftSentName { get; set; }
    public DateTime? DraftSentDate { get; set; }

    public string? DraftConfirmId { get; set; }
    public string? DraftConfirmName { get; set; }
    public DateTime? DraftConfirmDate { get; set; }

    public string? FinalSentId { get; set; }
    public string? FinalSenderName { get; set; }
    public DateTime? FinalSentDate { get; set; }

    public string? FinalConfirmId { get; set; }
    public string? FinalConfirmName { get; set; }
    public DateTime? FinalConfirmDate { get; set; }

    public string? SignedId { get; set; }
    public string? SignedName { get; set; }
    public DateTime? SignedDate { get; set; }

    public string? VerifiedId { get; set; }
    public string? VerifiedName { get; set; }
    public DateTime? VerifiedDate { get; set; }

    public string? FinalVerifiedId { get; set; }
    public string? FinalVerifiedName { get; set; }
    public DateTime? FinalVerifiedDate { get; set; }

    public DateTime DateCreated { get; set; }

    public string CreatedById { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
}