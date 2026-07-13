using Microsoft.JSInterop;
using WillApp.Client.Core.Http;
using WillApp.Client.Core.Http.Contracts.Requests;

namespace WillApp.Client.Core.Services;

public sealed class DocumentService : IDocumentService
{
    private readonly IDocumentRestService _documentRestService;
    private readonly IJSRuntime _jsRuntime;

    public DocumentService(IDocumentRestService documentRestService, IJSRuntime jsRuntime)
    {
        _documentRestService = documentRestService;
        _jsRuntime = jsRuntime;
    }

    public async Task DownloadAsync(long documentId, string documentName)
    {
        try
        {
            var response = await _documentRestService.GetFile(documentId);

            string stringWithoutDot = response.ContentType.Replace(".", "");

            await _jsRuntime.InvokeAsync<object>("generateFileWithContent", documentName, Convert.ToBase64String(response.FileBytes), stringWithoutDot);

            // if (response.IsSuccessStatusCode)
            // {
            //     var content = await response.Content.ReadAsStreamAsync();
            //
            //     // Serve the file to the browser
            //     var fileInfo = new FileInfo(documentName); // Provide your desired file name
            //     var extension = Path.GetExtension(fileInfo.Name);
            //
            //     // Open the file in a new browser tab
            //     await using var memoryStream = new MemoryStream();
            //     await content.CopyToAsync(memoryStream);
            //     var fileBytes = memoryStream.ToArray();
            //     var contentType = "application/octet-stream";
            //     var fileName = $"filename{extension}";
            //
            //     // Serve the file to the browser
            //     var byteArrayContent = new ByteArrayContent(fileBytes);
            //     byteArrayContent.Headers.Add("Content-Type", contentType);
            //     byteArrayContent.Headers.Add("Content-Disposition", $"attachment; filename={fileName}");
            //     var httpResponseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            //     {
            //         Content = byteArrayContent
            //     };
            //
            //
            //
            //     //
            //     // if (documentName.Contains("pdf"))
            //     // {
            //     //
            //     // }
            //     // else
            //     // {
            //     //     await _jsRuntime.InvokeAsync<object>("saveAsFile", documentName, fileBytes);
            //     // }
            //
            // }
            // else
            // {
            //     // Handle error
            // }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}