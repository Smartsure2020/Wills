using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ojave.Core.DependencyInjection;
using Quartz;
using WillApp.Server.DataAccess;
using WillApp.Server.DataAccess.Recovery;
using WillApp.Server.Routines;
using WillApp.Server.S3;
using WillApp.Server.Security;
using WillApp.Server.Shared;
using WillApp.Server.Shared.Settings;

namespace WillApp.Server;

public class Program
{
    private static string corsPolicy = nameof(corsPolicy);
    private const string HistoricalIssuer = "https://auth.ojave.com/realms/elevate-protector";

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
        var isRecovery = builder.Environment.IsEnvironment("Recovery");

        builder.Services.AddSharedLayer(builder.Configuration);
        builder.Services.AddDataLayer();

        // Add services to the container.

        // Actuator Probes for Kubernetes Deployments
        // TODO: Need to harden to properly report state of API like DB Connection: https://github.com/Xabaril/AspNetCore.Diagnostics.HealthChecks?tab=readme-ov-file#Health-Checks
        builder.Services.AddHealthChecks();

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddControllers();

        builder.Services.AddScoped<IStorageService>(_ =>
            isRecovery ? new RecoveryStorageService() : new StorageService());

        builder.Services.AddMemoryCache();
        builder.Services.AddOutputCache(cfg =>
        {
            cfg.AddPolicy("MainCache", bldr =>
            {
                bldr.Expire(TimeSpan.FromHours(2));
            });
        });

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

                    var productionOrigins = allowedOrigins is { Length: > 0 }
                        ? allowedOrigins
                        :
                        [
                            "https://localhost:7257",
                            "https://localhost:7237",
                            "https://elevateprotector.online",
                            "https://www.elevateprotector.online",
                            "https://coreapi.elevateprotector.online",
                            "https://db.elevateprotector.online"
                        ];

                    policyBuilder.WithOrigins(productionOrigins)
                        .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH")
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
        });

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                if (isRecovery)
                {
                    var metadataAddress = builder.Configuration["Authentication:MetadataAddress"]
                        ?? builder.Configuration["WILLAPP_KEYCLOAK_METADATA_ADDRESS"]
                        ?? "http://keycloak:8080/realms/elevate-protector/.well-known/openid-configuration";
                    var issuer = builder.Configuration["Authentication:Issuer"]
                        ?? builder.Configuration["WILLAPP_KEYCLOAK_PUBLIC_AUTHORITY"]
                        ?? "http://localhost:8081/realms/elevate-protector";
                    var expectedClient = builder.Configuration["Authentication:ClientId"]
                        ?? builder.Configuration["WILLAPP_OIDC_CLIENT_ID"]
                        ?? "elevate-web";

                    options.MetadataAddress = metadataAddress;
                    options.RequireHttpsMetadata = false;
                    options.BackchannelHttpHandler = new RecoveryKeycloakBackchannelHandler(
                        issuer,
                        builder.Configuration["Authentication:InternalAuthority"]
                            ?? builder.Configuration["WILLAPP_KEYCLOAK_INTERNAL_AUTHORITY"]
                            ?? "http://keycloak:8080/realms/elevate-protector");
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = issuer,
                        ValidateIssuer = true,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,
                        NameClaimType = "sub"
                    };
                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = context =>
                        {
                            var authorizedParty = context.Principal?.FindFirst("azp")?.Value;
                            var audiences = context.Principal?.FindAll("aud").Select(c => c.Value) ?? [];

                            if (authorizedParty == expectedClient || audiences.Contains(expectedClient))
                            {
                                return Task.CompletedTask;
                            }

                            context.Fail("Token was not issued for the expected local recovery client.");
                            return Task.CompletedTask;
                        }
                    };

                    return;
                }

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Authentication:Issuer"] ?? HistoricalIssuer,
                    ValidateIssuer = true,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = "sub"
                };
                options.Authority = builder.Configuration["Authentication:Authority"] ?? HistoricalIssuer;
                options.MetadataAddress = builder.Configuration["Authentication:MetadataAddress"];
                options.RequireHttpsMetadata = true;

                var nonRecoveryExpectedClient = builder.Configuration["Authentication:ClientId"]
                    ?? builder.Configuration["WILLAPP_OIDC_CLIENT_ID"]
                    ?? "elevate-web";

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var authorizedParty = context.Principal?.FindFirst("azp")?.Value;
                        var audiences = context.Principal?.FindAll("aud").Select(c => c.Value) ?? [];

                        if (authorizedParty == nonRecoveryExpectedClient || audiences.Contains(nonRecoveryExpectedClient))
                        {
                            return Task.CompletedTask;
                        }

                        context.Fail("Token was not issued for the expected client.");
                        return Task.CompletedTask;
                    }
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

        if (app.Environment.IsEnvironment("Recovery"))
        {
            RecoveryDatabaseBootstrap.EnsureCreatedAndSeedAsync(app.Services, app.Configuration, app.Environment)
                .GetAwaiter()
                .GetResult();
        }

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
