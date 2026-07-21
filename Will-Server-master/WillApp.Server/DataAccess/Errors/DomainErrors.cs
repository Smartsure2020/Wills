using System.Runtime.InteropServices.JavaScript;

namespace WillApp.Server.DataAccess.Errors;

public static class DomainErrors
{
    public static readonly Error DbInsert = new(
        "Db.Insert",
        "Unable to insert entity");

    public static readonly Error EntityNotFound = new(
        "Db.EntityNotFound",
        "Entity not found");

    public static readonly Error AlreadyExists = new(
        "Db.AlreadyExists",
        "Entity already exists");

    public static readonly Error InvalidLookup = new(
        "Validation.InvalidLookup",
        "One or more lookup values are not configured for this environment");
}
