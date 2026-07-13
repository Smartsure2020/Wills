namespace WillApp.Server.DataAccess.Entities;

public sealed class MailEntity
{
    public int Id { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}