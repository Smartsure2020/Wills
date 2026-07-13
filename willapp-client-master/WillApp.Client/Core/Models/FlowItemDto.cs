namespace WillApp.Client.Core.Models;

public sealed class FlowItemDto
{
    public int Id { get; set; }
    public int FlowTypeId { get; set; }
    public string FlowType { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string Customer { get; set; } = string.Empty;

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

    public string CreatedById { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    
    private DateTime _currentTime = DateTime.Now;

    public string ClientConfirmWaitTime
    {
        get
        {
            if (DateCreated == DateTime.MinValue) return string.Empty;

            return $"{(_currentTime - DateCreated).Days}d {(_currentTime - DateCreated).Hours}hrs";
        }
    }

    public string RecievedWaitTime
    {
        get
        {
            if (!ReceivedDate.HasValue)
            {
                return string.Empty;
            }

            return $"{(ClientConfirmDate.Value - ReceivedDate.Value).Days}d {(ClientConfirmDate.Value - ReceivedDate.Value).Hours}hrs";
        }
    }

    public string DraftSentWaitTime
    {
        get
        {
            if (!DraftSentDate.HasValue)
            {
                return string.Empty;
            }

            return $"{(ReceivedDate.Value - DraftSentDate.Value).Days}d {(ReceivedDate.Value - DraftSentDate.Value).Hours}hrs";
        }
    }

    public string DraftApprovedWaitTime
    {
        get
        {
            if (!DraftConfirmDate.HasValue)
            {
                return string.Empty;
            }

            return $"{(DraftSentDate.Value - DraftConfirmDate.Value).Days}d {(DraftSentDate.Value - DraftConfirmDate.Value).Hours}hrs";
        }
    }

    public string FinalSentWaitTime
    {
        get
        {
            if (!FinalSentDate.HasValue)
            {
                return string.Empty;
            }

            return $"{(DraftConfirmDate.Value - FinalSentDate.Value).Days}d {(DraftConfirmDate.Value - FinalSentDate.Value).Hours}hrs";
        }
    }

    public string FinalApprovedWaitTime
    {
        get
        {
            if (!FinalConfirmDate.HasValue)
            {
                return string.Empty;
            }

            return $"{(FinalSentDate.Value - FinalConfirmDate.Value).Days}d {(FinalSentDate.Value - FinalConfirmDate.Value).Hours}hrs";
        }
    }

    public string SignedWaitTime
    {
        get
        {
            if (!SignedDate.HasValue)
            {
                return string.Empty;
            }

            return $"{(FinalConfirmDate.Value - SignedDate.Value).Days}d {(FinalConfirmDate.Value - SignedDate.Value).Hours}hrs";
        }
    }

    public string VerifiedWaitTime
    {
        get
        {
            if (!VerifiedDate.HasValue)
            {
                return string.Empty;
            }

            return $"{(SignedDate.Value - VerifiedDate.Value).Days}d {(FinalConfirmDate.Value - VerifiedDate.Value).Hours}hrs";
        }
    }

    public string ClientVerifiedWaitTime
    {
        get
        {
            if (!FinalVerifiedDate.HasValue)
            {
                return string.Empty;
            }

            return $"{(VerifiedDate.Value - FinalVerifiedDate.Value).Days}d {(VerifiedDate.Value - FinalVerifiedDate.Value).Hours}hrs";
        }
    }
}
