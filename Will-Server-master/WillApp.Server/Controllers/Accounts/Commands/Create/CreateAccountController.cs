using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.DataAccess.Entities;
using WillApp.Server.Security;
using WillApp.Server.Shared.Mail;
using WillApp.Server.Shared.Providers;

namespace WillApp.Server.Controllers.Accounts.Commands.Create;

[Authorize]
[ApiController]
[Route(RouteProvider.Account)]
public sealed class CreateAccountController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IMailTemplator _mailTemplator;
    private readonly IRecordAuthorizationService _recordAuthorization;

    public CreateAccountController(IApplicationDbContext context, IMailTemplator mailTemplator, IRecordAuthorizationService recordAuthorization)
    {
        _context = context;
        _mailTemplator = mailTemplator;
        _recordAuthorization = recordAuthorization;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateAccountRequest request, CancellationToken cancellationToken)
    {
        if (!await _recordAuthorization.CanManageAllAsync(cancellationToken))
            return Forbid();

        if (string.IsNullOrWhiteSpace(request.KeycloakId)) return BadRequest("Could not find required id");

        var account = new Account()
        {
            Id = request.KeycloakId,
            CustomerId = request.CustomerId,
            AccountTypeId = request.AccountTypeId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            ContactNumber = request.ContactNumber,
            Email = request.Email,
            DateCreated = DateTime.Now,
            Active = true,
            ManageAll = request.ManageAll
        };

        _context.Account.Add(account);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception e)
        {
            return Problem("Failed to create account", null, 500);
        }

        if (request.AccountTypeId == 3)
        {
            var customer = await _context.Customer
                .Where(c => c.Id == request.CustomerId)
                .FirstOrDefaultAsync(cancellationToken);

            if (customer is not null)
            {
                var templateVariables = new Dictionary<string, string>
                {
                    { "User", customer.FirstName + " " + customer.LastName },
                    { "Username", request.Email },
                };

                var mailBody = _mailTemplator.BuildFromTemplate(templateVariables, "AccountCreated");

                _context.Mail.Add(new MailEntity()
                {
                    Address = request.Email,
                    Subject = "Elevate Protector Account Created",
                    Body = mailBody
                });
            }
        }
        else
        {
            var templateVariables = new Dictionary<string, string>
            {
                { "User", request.FirstName + " " + request.LastName },
                { "Username", request.Email },
            };

            var mailBody = _mailTemplator.BuildFromTemplate(templateVariables, "BrokerAccountCreated");

            _context.Mail.Add(new MailEntity()
            {
                Address = request.Email,
                Subject = "Elevate Protector Broker Account Created",
                Body = mailBody
            });
        }

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception e)
        {

        }

        return Ok(account);
    }
}
