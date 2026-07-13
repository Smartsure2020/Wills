using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Mappings;

public static class FlowMappings
{
    public static IQueryable<FlowItemDto> MapToFlowDto(this IQueryable<Flow> entity)
        => entity.Select(c => new FlowItemDto()
        {
            Id = c.Id,
            FlowTypeId = c.FlowTypeId,
            FlowType = c.FlowType.Description,
            CustomerId = c.CustomerId,
            Customer = c.Customer.FirstName + " " + c.Customer.LastName,
            CreatedById = c.CreatedBy,
            CreatedBy = c.Account.FirstName + " " + c.Account.LastName,
            DateCreated = c.DateCreated,
            ClientConfirmId = c.ClientConfirmId,
            ClientConfirmDate = c.ClientConfirmDate,
            ReceivedId = c.ReceivedId,
            ReceivedDate = c.ReceivedDate,
            DraftSentId = c.DraftSentId,
            DraftSentDate = c.DraftSentDate,
            DraftConfirmId = c.DraftConfirmId,
            DraftConfirmDate = c.DraftConfirmDate,
            FinalSentId = c.FinalSentId,
            FinalSentDate = c.FinalSentDate,
            FinalConfirmId = c.FinalConfirmId,
            FinalConfirmDate = c.FinalConfirmDate,
            SignedId = c.SignedId,
            SignedDate = c.SignedDate,
            VerifiedId = c.VerifiedId,
            VerifiedDate = c.VerifiedDate,
            FinalVerifiedId = c.FinalVerifiedId,
            FinalVerifiedDate = c.FinalVerifiedDate
        });

    public static FlowItemDto MapToFlowDto(this Flow c)
        => new()
        {
            Id = c.Id,
            FlowTypeId = c.FlowTypeId,
            FlowType = c.FlowType.Description,
            CustomerId = c.CustomerId,
            Customer = c.Customer.FirstName + " " + c.Customer.LastName,
            CreatedById = c.CreatedBy,
            CreatedBy = c.Account.FirstName + " " + c.Account.LastName,
            DateCreated = c.DateCreated,
            ClientConfirmId = c.ClientConfirmId,
            ClientConfirmDate = c.ClientConfirmDate,
            ReceivedId = c.ReceivedId,
            ReceivedDate = c.ReceivedDate,
            DraftSentId = c.DraftSentId,
            DraftSentDate = c.DraftSentDate,
            DraftConfirmId = c.DraftConfirmId,
            DraftConfirmDate = c.DraftConfirmDate,
            FinalSentId = c.FinalSentId,
            FinalSentDate = c.FinalSentDate,
            FinalConfirmId = c.FinalConfirmId,
            FinalConfirmDate = c.FinalConfirmDate,
            SignedId = c.SignedId,
            SignedDate = c.SignedDate,
            VerifiedId = c.VerifiedId,
            VerifiedDate = c.VerifiedDate,
            FinalVerifiedId = c.FinalVerifiedId,
            FinalVerifiedDate = c.FinalVerifiedDate
        };
}