using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ojave.Core.DependencyInjection;
using Quartz;
using WillApp.Server.Core.Configs;
using WillApp.Server.DataAccess;
using WillApp.Server.Routines;
using WillApp.Server.S3;
using WillApp.Server.Security;
using WillApp.Server.Shared;
using WillApp.Server.Shared.Settings;

namespace WillApp.Server;

public class Program
{
    private static string corsPolicy = nameof(corsPolicy);
    private static readonly string[] configureOptions = ["https://auth.ojave.com/realms/elevate-protector"];

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

        builder.Services.AddSharedLayer(builder.Configuration);
        builder.Services.AddDataLayer();

        // Add services to the container.

        // Actuator Probes for Kubernetes Deployments
        // TODO: Need to harden to properly report state of API like DB Connection: https://github.com/Xabaril/AspNetCore.Diagnostics.HealthChecks?tab=readme-ov-file#Health-Checks
        builder.Services.AddHealthChecks();

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddControllers();

        builder.Services.AddScoped<IStorageService, StorageService>();

        builder.Services.AddMemoryCache();
        builder.Services.AddOutputCache(cfg =>
        {
            cfg.AddPolicy("MainCache", bldr =>
            {
                bldr.Expire(TimeSpan.FromHours(2));
            });
        });

        var isRecovery = builder.Environment.IsEnvironment("Recovery");
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? builder.Configuration["WILLAPP_CORS_ALLOWED_ORIGINS"]?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        builder.Services.AddCors(options =>
        {
            options.AddPolicy(corsPolicy,
                policyBuilder =>
                {
                    if (isRecovery)
                    {
                        policyBuilder.WithOrigins(allowedOrigins is { Length: > 0 }
                                ? allowedOrigins
                                : ["http://localhost:5080"])
                            .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH")
                            .AllowAnyHeader()
                            .AllowCredentials();

                        return;
                    }

                    policyBuilder.WithOrigins(
                            "https://localhost:7257",
                            "https://localhost:7237",
                            "https://elevateprotector.online",
                            "https://www.elevateprotector.online",
                            "https://coreapi.elevateprotector.online",
                            "https://db.elevateprotector.online")
                        .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH")
                        .AllowAnyHeader()
                        .SetIsOriginAllowedToAllowWildcardSubdomains()
                        .SetIsOriginAllowed(origin => true)
                        .AllowCredentials();
                });
        });

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidIssuers = configureOptions,
                    IssuerSigningKey = RSAKeyConfig.Create(builder.Environment),
                    ValidateIssuer = true,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        builder.Services.AddQuartz(options =>
        {
            options
                .AddJob<SendMailsRoutine>(JobKey.Create(nameof(SendMailsRoutine)))
                .AddTrigger(trigger => trigger.ForJob(nameof(SendMailsRoutine))
                    .WithSimpleSchedule(schedule => schedule.WithIntervalInMinutes(2)
                        .RepeatForever()));
        });

        builder.Services.AddQuartzHostedService(options =>
        {
            options.WaitForJobsToComplete = true;
            options.AwaitApplicationStarted = true;
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.

        app.MapHealthChecks("/readyz");
        app.UseRouting();
        app.UseCors(corsPolicy);
        if (!app.Environment.IsEnvironment("Recovery"))
        {
            app.UseHttpsRedirection();
        }
        app.UseAuthentication();
        app.UseExceptionHandler();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
