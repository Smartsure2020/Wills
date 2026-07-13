namespace WillApp.Server.Shared.Settings;

public sealed class MailSettings
{
    public string? Host { get; init; }
    public int Port { get; init; }
    public string? DisplayName { get; init; }
    public string? Mail { get; init; }
    public string? Username { get; init; }
    public string? Password { get; init; }
}