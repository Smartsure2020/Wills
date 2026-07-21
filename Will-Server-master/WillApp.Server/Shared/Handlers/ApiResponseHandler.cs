using Microsoft.AspNetCore.Mvc;

namespace WillApp.Server.Shared.Handlers;

public static class ApiResponseHandler
{
    public static IActionResult BadRequest(params string[] errorMessage)
        => new ObjectResult(new ApiErrorMessage(400, errorMessage ))
        {
            StatusCode = 400
        };

    public static IActionResult BadRequest(string errorMessage)
        => new ObjectResult(new ApiErrorMessage(400, new[] { errorMessage }))
        {
            StatusCode = 400
        };

    public static IActionResult ServerError(string errorMessage)
        => new ObjectResult(new ApiErrorMessage(500, new[] { errorMessage }))
        {
            StatusCode = 500
        };

    public static IActionResult ServerError(params string[] errorMessages)
        => new ObjectResult(new ApiErrorMessage(500, errorMessages ))
        {
            StatusCode = 500
        };

    public static IActionResult ServerError(string message, string requestId)
        => new ObjectResult(new ApiErrorMessage(500, new[] { message }, requestId))
        {
            StatusCode = 500
        };
}


public sealed class ApiErrorMessage
{
    public ApiErrorMessage(int statusCode, string[] errorMessage, string? requestId = null)
    {
        StatusCode = statusCode;
        ErrorMessage = errorMessage;
        RequestId = requestId;
    }

    public int StatusCode { get; }
    public string[] ErrorMessage { get; }
    public string? RequestId { get; }
}
