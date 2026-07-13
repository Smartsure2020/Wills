using Refit;
using WillApp.Client.Core.Http.Contracts.Requests;
using WillApp.Client.Core.Models;

namespace WillApp.Client.Core.Http;

public interface IDocumentRestService
{
    [Get("/Document/Templates")]
    Task<ParentDocumentDto> GetTemplates(TemplatesRequest request);

    [Get("/Document/FlowItemDocuments")]
    Task<List<DocumentItemDto>> GetFlowItemDocuments(int flowItemId);

    [Post("/Document/Upload")]
    Task<ApiResponse<DocumentItemDto>> UploadDocument(DocumentAddRequest request);

    [Post("/Document/AddTemplateItem")]
    Task<ApiResponse<string>> AddTemplateItem(AddTemplateItemRequest request);

    [Delete("/Document/RemoveTemplateItem")]
    Task<ApiResponse<string>> RemoveTemplateItem(long templateId);

    [Get("/Document/Download")]
    Task<CommonFileItem> GetFile(long documentId);

    [Get("/Document/Download")]
    Task<HttpResponseMessage> Download(long documentId);

    [Delete("/Document/delete")]
    Task<ApiResponse<string>> Delete([Query] long documentId);

    [Post("/Document/Move")]
    Task<ApiResponse<string>> Move(MoveDocumentRequest request);
}
