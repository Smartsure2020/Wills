using Refit;
using WillApp.Client.Core.Http.Contracts;
using WillApp.Client.Core.Middleware;

namespace WillApp.Client.Core.Http;

public static class RegisterHttpLayer
{
    private static readonly string baseAddress = $"{StringProvider.ApiAddress}/api";

    public static IServiceCollection AddHttpLayer(this IServiceCollection services)
    {
        services.AddTransient<OIDCTokenHandler>();

        // Keycloak Api

        services.AddRefitClient<IKeycloakIdentityRestService>(new RefitSettings()
        {
            ContentSerializer = new NewtonsoftJsonContentSerializer()
        })
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(StringProvider.KeyCloakApiAddress))
        .AddHttpMessageHandler<OIDCTokenHandler>();

        // Protector Api

        services.AddRefitClient<IAccountRestService>(new RefitSettings()
        {
            ContentSerializer = new NewtonsoftJsonContentSerializer()
        })
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
        .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<ICustomerRestService>(new RefitSettings()
        {
            ContentSerializer = new NewtonsoftJsonContentSerializer()
        })
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
        .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IDataRestService>(new RefitSettings()
        {
            ContentSerializer = new NewtonsoftJsonContentSerializer()
        })
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
        .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IDocumentRestService>(new RefitSettings()
        {
            ContentSerializer = new NewtonsoftJsonContentSerializer()
        })
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
        .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IFlowRestService>(new RefitSettings()
        {
            ContentSerializer = new NewtonsoftJsonContentSerializer()
        })
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
        .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IWillIntakeRestService>(new RefitSettings()
        {
            ContentSerializer = new NewtonsoftJsonContentSerializer()
        })
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
        .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IEstateMatterRestService>(new RefitSettings()
        {
            ContentSerializer = new NewtonsoftJsonContentSerializer()
        })
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
        .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IEstateCalculatorRestService>(new RefitSettings()
        {
            ContentSerializer = new NewtonsoftJsonContentSerializer()
        })
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
        .AddHttpMessageHandler<OIDCTokenHandler>();

        return services;
    }

    private static void AddHttpMessageHandler<T>()
    {
        throw new NotImplementedException();
    }
}
