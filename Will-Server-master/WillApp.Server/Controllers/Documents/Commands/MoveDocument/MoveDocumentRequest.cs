using Microsoft.AspNetCore.Mvc;

namespace WillApp.Server.Controllers.Documents.Commands.MoveDocument;

public sealed class MoveDocumentRequest
{
    public long ParentId { get; set; }
    public List<long> Documents { get; set; } = [];
}