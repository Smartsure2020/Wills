using WillApp.Server.Shared.Configs;
using WillApp.Server.Shared.Handlers;
using WillApp.Server.Shared.Mail;
using WillApp.Server.Shared.Services;
using WillApp.Server.Shared.Settings;

namespace WillApp.Server.Shared;

public static class RegisterLayer
{
    public static IServiceCollection AddSharedLayer(this IServiceCollection services, ConfigurationManager configurationManager)
    {
        services.AddSingleton<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IMailTemplator, MailTemplator>();
        services.AddScoped<IEmailService, EmailService>();

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        SettingsConfig.Register(services, configurationManager);

        return services;
    }
}