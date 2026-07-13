namespace WillApp.Client.Core.Services;

public interface IDocumentService
{
    Task DownloadAsync(long documentId, string documentName);
}