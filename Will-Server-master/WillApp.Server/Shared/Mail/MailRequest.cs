namespace WillApp.Server.Shared.Mail;

public sealed class MailRequest
{
    public MailRequest(string toEmail, string subject, string body)
    {
        ToEmail = toEmail;
        Subject = subject;
        Body = body;
    }

    public string ToEmail { get; private init; }
    public string Subject { get; private init; }
    public string Body { get; private init; }
}