using WillApp.Server.DataAccess.Dtos;
using WillApp.Server.DataAccess.Entities;

namespace WillApp.Server.DataAccess.Mappings;

public static class RelationEntityMappings
{
    public static Relation MapToRelation(this RelationDto dto)
        => new Relation()
        {
            Id = dto.Id,
            RelationTypeId = dto.RelationTypeId,
            Title = dto.Title,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            ContactNumber = dto.ContactNumber,
        };
}