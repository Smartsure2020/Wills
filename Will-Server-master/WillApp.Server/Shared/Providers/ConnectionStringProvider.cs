namespace WillApp.Server.Shared.Providers;

public static class ConnectionStringProvider
{
    private const string _local = "Host=localhost; Database=dev_will; Username=postgres; Password=";
    private const string _prod = "Host=; Database=prod_will; Username=postgres; Password=";
    public static string Connection => Environment.GetEnvironmentVariable("WILLAPP_DB_CONNECTION") ?? _local;
}
