using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Dtos.Requests;
using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Mappings;

public static class DocumentMappings
{
    public static IQueryable<ParentDocumentDto> MapToParentDocumentDto(this IQueryable<Document> entity)
        => entity.Select(c => new ParentDocumentDto()
        {
            ParentId = c.Id,
            Parent = c.DocumentName
        });

    public static IQueryable<DocumentItemDto> MapToDocumentDto(this IQueryable<Document> entity)
        => entity.Select(c => new DocumentItemDto()
        {
            Id = c.Id,
            ParentId = c.ParentId,
            CustomerId = c.CustomerId,
            DocumentName = c.DocumentName,
            Path = c.Path,
            InVault = c.InVault,
            IsFolder = c.IsFolder,
            Password = c.Password,
            ContentType = c.ContentType,
            CreatedBy = c.CreatedByAccount.FirstName + " " + c.CreatedByAccount.LastName,
            DateCreated = c.DateCreated
        });

    public static DocumentItemDto MapToDocumentDto(this Document entity)
        => new()
        {
            Id = entity.Id,
            ParentId = entity.ParentId,
            CustomerId = entity.CustomerId,
            DocumentName = entity.DocumentName,
            Path = entity.Path,
            InVault = entity.InVault,
            Password = entity.Password,
            IsFolder = entity.IsFolder,
            ContentType = entity.ContentType,
            CreatedBy = entity.CreatedByAccount.FirstName + " " + entity.CreatedByAccount.LastName,
            DateCreated = entity.DateCreated
        };

    public static Document MapToDocument(this DocumentAddDto dto, string createdById)
        => new()
        {
            ParentId = dto.ParentId,
            CustomerId = dto.CustomerId,
            DocumentName = dto.DocumentName,
            Password = dto.Password,
            IsFolder = dto.IsFolder,
            InVault = dto.InVault,
            CreatedBy = createdById,
            DateCreated = DateTime.Now,
            Active = true
        };
}