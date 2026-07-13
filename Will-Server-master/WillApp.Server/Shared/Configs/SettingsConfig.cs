using WillApp.Server.Shared.Settings;

namespace WillApp.Server.Shared.Configs;

public static class SettingsConfig
{
    public static void Register(IServiceCollection services, ConfigurationManager configurationManager)
    {
        services.Configure<MailSettings>(configurationManager.GetSection("MailSettings"));
    }
}