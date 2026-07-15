using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ojave.Core.Data;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.Security;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Mail;
using WillApp.Server.Shared.Providers;
using WillApp.Server.Shared.Services;

namespace WillApp.Server.Controllers.Flows.Commands.CreateFlow;

[Authorize]
[ApiController]
[Route(RouteProvider.Flow)]
public sealed class CreateFlowController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMailTemplator _mailTemplator;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public CreateFlowController(IApplicationDbContext context, ICurrentUserService currentUserService, IMailTemplator mailTemplator, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _currentUserService = currentUserService;
        _mailTemplator = mailTemplator;
        _recordAuthorization = recordAuthorization;
    }

    [HttpPost(EndpointProvider.Flow.Create)]
    public async Task<IActionResult> Create(CreateFlowRequest request, CancellationToken cancellationToken)
    {
        if (request.FlowTypeId <= 0 || request.CustomerId <= 0) return BadRequest("Invalid inputs");

        if (!await _recordAuthorization.CanAccessCustomerAsync(request.CustomerId, cancellationToken))
            return Forbid();

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            List<FlowControlItem> flowControlItems = await _context.FlowControlItem
                .Where(c => c.FlowTypeId == request.FlowTypeId)
                .OrderBy(c => c.OrderBy)
                .ToListAsync(cancellationToken);

            FlowControl flowControl = new()
            {
                AssignedTo = _currentUserService.AccountId,
                CustomerId = request.CustomerId,
                FlowTypeId = request.FlowTypeId,
                DateCreated = DateTime.Now,
                CreatedBy = _currentUserService.AccountId
            };

            _context.FlowControl.Add(flowControl);
            await _context.SaveChangesAsync(cancellationToken);

            List<FlowItem> flowItems = [];

            foreach (var item in flowControlItems)
            {
                flowItems.Add(new FlowItem()
                {
                    FlowControlId = flowControl.Id,
                    FlowControlItemId = item.Id,
                    CheckedBy = null,
                    CheckedDate = null,
                    Applicable = true,
                    OrderBy = item.OrderBy
                });
            }

            _context.FlowItem.AddRange(flowItems);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);


            if (request.FlowTypeId == 2)
            {
                try
                {
                    var account = await _context.Account
                        .Where(c => c.Id == _currentUserService.AccountId)
                        .FirstOrDefaultAsync(cancellationToken);

                    var customer = await _context.Customer
                        .Where(c => c.Id == request.CustomerId)
                        .FirstOrDefaultAsync(cancellationToken);

                    var templateVariables = new Dictionary<string, string>
                    {
                        { "User", account.FirstName + " " + account.LastName },
                        { "Customer", customer.FirstName + " " + customer.LastName  },
                        { "CustomerId", customer.Id.ToString() },
                    };

                    var mailBody = _mailTemplator.BuildFromTemplate(templateVariables, "UpdateRequest");

                    _context.Mail.Add(new MailEntity()
                    {
                        Address = account.Email,
                        Subject = "Elevate Protector Will Update Request",
                        Body = mailBody
                    });

                    await _context.SaveChangesAsync(cancellationToken);
                }
                catch (Exception e)
                {

                }
            }



        }
        catch (Exception e)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Problem("Failed to create update", null, 500);
        }

        return Ok("Successfully created");
    }
}
