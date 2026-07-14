namespace WillApp.Client.Core.Providers;

public static class StringProvider
{
#if RECOVERY_LOCAL
    public const string ApiAddress = "http://localhost:5081";
    public const string KeyCloakApiAddress = "http://localhost:5999/unavailable-identity-manager";
#else
    public const string ApiAddress = "https://localhost:7257";
    //public const string ApiAddress = "https://coreapi.elevateprotector.online";
    public const string KeyCloakApiAddress = "https://identity-manager.elevateprotector.online";
#endif
}
