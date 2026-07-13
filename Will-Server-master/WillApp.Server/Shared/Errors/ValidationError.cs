namespace WillApp.Server.Shared.Errors;

public static class ValidationError
{
    public static readonly Error InvalidIdParam =
        new("ValidationError.InvalidIdParam", "The key passed is less than or equal to 0");

    public static readonly Error InvalidParam =
        new("ValidationError.InvalidParam", "A parameter passed was invalid");
}