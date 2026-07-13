using System.Reflection;
using Ojave.Core.DependencyInjection;
using WillApp.Server.DataAccess.Contexts;

namespace WillApp.Server.DataAccess;

public static class RegisterLayer
{
    public static IServiceCollection AddDataLayer(this IServiceCollection services)
    {
        //AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        services.AddScoped<IApplicationDbContext, ApplicationDbContext>();
        services.AddOjaveCore(Assembly.GetExecutingAssembly());
        return services;
    }
}