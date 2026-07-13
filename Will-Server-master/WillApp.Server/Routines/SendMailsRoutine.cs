using Microsoft.EntityFrameworkCore;
using Quartz;
using WillApp.Server.DataAccess.Contexts;
using WillApp.Server.Shared.Mail;

namespace WillApp.Server.Routines;

public sealed class SendMailsRoutine : IJob
{
    private readonly IApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public SendMailsRoutine(IEmailService emailService, IApplicationDbContext context)
    {
        _emailService = emailService;
        _context = context;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            var mailsToSend = await _context.Mail.ToListAsync();

            foreach (var mail in mailsToSend)
            {
                MailRequest mailRequest = new(mail.Address, mail.Subject, mail.Body);
                await _emailService.SendAsync(mailRequest);
                _context.Mail.Remove(mail);
            }

            await _context.SaveChangesAsync();
        }
        catch (Exception e)
        {

        }
    }
}