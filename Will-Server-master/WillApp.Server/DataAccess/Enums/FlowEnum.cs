namespace WillApp.Server.DataAccess.Enums;

public enum FlowEnum
{
    None,
    ClientConfirm,
    Received,
    DraftSent,
    DraftApproved,
    FinalSent,
    FinalApproved,
    Signed,
    Verified,
    ClientVerified
}