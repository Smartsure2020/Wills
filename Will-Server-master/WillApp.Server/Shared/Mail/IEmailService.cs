namespace WillApp.Server.Shared.Mail;

public interface IEmailService
{
    Task SendAsync(MailRequest mailRequest);
}