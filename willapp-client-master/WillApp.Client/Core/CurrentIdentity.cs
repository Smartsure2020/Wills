namespace WillApp.Client.Core;

public static class CurrentIdentity
{
    public static string Name { get; set; } = string.Empty;
    public static int CustomerId { get; set; }
    public static bool  IsCustomer { get; set; }
    public static bool ManageAll { get; set; }
}