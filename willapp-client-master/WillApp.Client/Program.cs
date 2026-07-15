using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using Blazored.Toast;
using WillApp.Client.Core.Configs;

namespace WillApp.Client;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");
        var inDevMode = builder.HostEnvironment.IsDevelopment();

        CultureConfig.Register();

        builder.Services.AddBlazoredLocalStorage();
        builder.Services.AddBlazoredToast();

        builder.Services.AddScoped<IComponentService, ComponentService>();
        builder.Services.AddScoped<INavigatorService, NavigatorService>();
        builder.Services.AddScoped<IDocumentService, DocumentService>();
        builder.Services.AddScoped<IIdentityService, IdentityService>();
        builder.Services.AddScoped<ICurrentIdentityService, CurrentIdentityService>();

        if (inDevMode)
        {
            builder.Services.AddOidcAuthentication(options =>
            {
#if RECOVERY_LOCAL
                options.ProviderOptions.Authority = "http://localhost:8081/realms/elevate-protector";
                options.ProviderOptions.RedirectUri = "http://localhost:5080/authentication/login-callback";
                options.ProviderOptions.PostLogoutRedirectUri = "http://localhost:5080/";
#else
                options.ProviderOptions.Authority = "https://auth.ojave.com/realms/elevate-protector";
                options.ProviderOptions.RedirectUri = "https://localhost:7237/authentication/login-callback";
#endif
                options.ProviderOptions.ClientId = "elevate-web";
                options.ProviderOptions.ResponseType = "code";
            });
        }
        else
        {
            builder.Services.AddOidcAuthentication(options =>
            {
#if RECOVERY_LOCAL
                options.ProviderOptions.Authority = "http://localhost:8081/realms/elevate-protector";
                options.ProviderOptions.RedirectUri = "http://localhost:5080/authentication/login-callback";
                options.ProviderOptions.PostLogoutRedirectUri = "http://localhost:5080/";
#else
                options.ProviderOptions.Authority = "https://auth.ojave.com/realms/elevate-protector";
                options.ProviderOptions.RedirectUri = "https://elevateprotector.online/authentication/login-callback";
#endif
                options.ProviderOptions.ClientId = "elevate-web";
                options.ProviderOptions.ResponseType = "code";
            });
        }

        builder.Services.AddHttpLayer();

        builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

        builder.Logging.SetMinimumLevel(LogLevel.Error);

        builder.Services.AddAuthorizationCore();

        await builder.Build().RunAsync();
    }
}
