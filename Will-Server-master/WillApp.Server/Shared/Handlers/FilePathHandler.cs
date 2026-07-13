namespace WillApp.Server.Shared.Handlers;

public static class FilePathHandler
{
    public static string GetFullPath(int customerId, string documentName)
    {
        string uniqueDocFromGuid = Guid.NewGuid().ToString()[..6];
        return $"Customer_{customerId}/{uniqueDocFromGuid}_{documentName}";
    }
}