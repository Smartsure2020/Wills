namespace WillApp.Server.Shared.Providers;

public static class RouteProvider
{
    private const string _baseRoute = "/api/";
    public const string Account = $"{_baseRoute}{nameof(Account)}";
    public const string Customer = $"{_baseRoute}{nameof(Customer)}";
    public const string Data = $"{_baseRoute}{nameof(Data)}";
    public const string Document = $"{_baseRoute}{nameof(Document)}";
    public const string Flow = $"{_baseRoute}{nameof(Flow)}";
    public const string WillIntake = $"{_baseRoute}{nameof(WillIntake)}";
    public const string EstateMatter = $"{_baseRoute}{nameof(EstateMatter)}";
    public const string EstateCalculator = $"{_baseRoute}{nameof(EstateCalculator)}";
}