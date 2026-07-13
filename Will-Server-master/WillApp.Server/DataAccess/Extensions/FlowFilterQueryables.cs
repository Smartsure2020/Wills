using WillApp.Server.DataAccess.Entities;
using WillApp.Server.DataAccess.Enums;

namespace WillApp.Server.DataAccess.Extensions;

public static class FlowFilterQueryables
{
    public static IQueryable<FlowControl> FilterByAdmin(this IQueryable<FlowControl> entity, bool manageAll, string userId)
        => entity.Where(c => manageAll == true || c.AssignedTo == userId);

    public static IQueryable<Flow> FilterByFlowType(this IQueryable<Flow> entity, int flowTypeId)
        => entity.Where(c => flowTypeId == 0 || c.FlowTypeId == flowTypeId);

    public static IQueryable<FlowControl> FilterByFlowTypes(this IQueryable<FlowControl> entity, int flowTypeId)
    {
        if (flowTypeId is 1 or 2)
        {
            return entity.Where(c => c.FlowTypeId == 1 || c.FlowTypeId == 2);
        }

        return entity.Where(c => flowTypeId == 0 || c.FlowTypeId == flowTypeId);
    }

    public static IQueryable<Flow> FilterByCustomer(this IQueryable<Flow> entity, string searchText)
        => entity.Where(c => string.IsNullOrWhiteSpace(searchText) ||
                             (c.Customer.FirstName.ToLower().Contains(searchText.ToLower())
                             || c.Customer.LastName.ToLower().Contains(searchText.ToLower())
                             || c.Customer.Email.ToLower().Contains(searchText.ToLower())));

    public static IQueryable<Flow> FilterByStage(this IQueryable<Flow> entity, FlowEnum flow)
    {
        return flow switch
        {
            FlowEnum.ClientConfirm => entity.Where(c => c.ClientConfirmDate != null && c.ReceivedDate == null),
            FlowEnum.Received => entity.Where(c => c.ReceivedDate != null && c.DraftSentDate == null),
            FlowEnum.DraftSent => entity.Where(c => c.DraftSentDate != null && c.DraftConfirmDate == null),
            FlowEnum.DraftApproved => entity.Where(c => c.DraftConfirmDate != null && c.FinalSentDate == null),
            FlowEnum.FinalSent => entity.Where(c => c.FinalSentDate != null && c.FinalConfirmDate == null),
            FlowEnum.FinalApproved => entity.Where(c => c.FinalConfirmDate != null && c.SignedDate == null),
            FlowEnum.Signed => entity.Where(c => c.SignedDate != null && c.VerifiedDate == null),
            FlowEnum.Verified => entity.Where(c => c.VerifiedDate != null && c.FinalVerifiedDate == null),
            _ => entity
        };
    }
}