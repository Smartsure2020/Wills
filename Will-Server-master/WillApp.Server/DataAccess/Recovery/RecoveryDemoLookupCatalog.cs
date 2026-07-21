namespace WillApp.Server.DataAccess.Recovery;

public sealed record RecoveryDemoLookup(int Id, string Description);

public static class RecoveryDemoLookupCatalog
{
    public const string EnableDemoLookupsKey = "Recovery:EnableDemoLookups";

    public static IReadOnlyList<RecoveryDemoLookup> Countries { get; } =
    [
        new(9001, "South Africa (Recovery demo only)")
    ];

    public static IReadOnlyList<RecoveryDemoLookup> MaritalStatuses { get; } =
    [
        new(9011, "Single"),
        new(9012, "Married"),
        new(9013, "Divorced"),
        new(9014, "Widowed")
    ];

    public static IReadOnlyList<RecoveryDemoLookup> RelationTypes { get; } =
    [
        new(9021, "Spouse (Recovery demo only)"),
        new(9022, "Child (Recovery demo only)"),
        new(9023, "Next of Kin (Recovery demo only)"),
        new(9024, "Other (Recovery demo only)")
    ];

    public static IReadOnlyList<RecoveryDemoLookup> Wishes { get; } =
    [
        new(9031, "Not specified - pending management decision")
    ];

    public static bool IsEnabled(IConfiguration configuration)
        => bool.TryParse(configuration[EnableDemoLookupsKey], out var enabled) && enabled;
}
