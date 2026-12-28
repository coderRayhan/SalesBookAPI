
using Application.Common.Exceptions;
using Application.Common.Models;
using Ardalis.GuardClauses;
using Microsoft.AspNetCore.Diagnostics;

namespace API.Middlewares;

public sealed class CustomExceptionHandler : IExceptionHandler
{
    private readonly ILogger<CustomExceptionHandler> _logger;

    private readonly Dictionary<Type, Func<HttpContext, Exception, Task>>
        _exceptionHandlers;

    public CustomExceptionHandler(
        ILogger<CustomExceptionHandler> logger)
    {
        _logger = logger;

        _exceptionHandlers = new()
        {
            { typeof(ValidationException), HandleValidationException },
            { typeof(NotFoundException), HandleNotFoundException },
            { typeof(UnauthorizedAccessException), HandleUnauthorizedAccessException },
            { typeof(ForbiddenAccessException), HandleForbiddenAccessException }
        };
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var exceptionType = exception.GetType();

        if (!_exceptionHandlers.TryGetValue(
            exceptionType, out var handler))
        {
            return false;
        }

        _logger.LogWarning(
            exception,
            "Exception occurred: {Message}",
            exception.Message);

        await handler(httpContext, exception);

        return true;
    }

    private static async Task HandleValidationException(
        HttpContext context,
        Exception ex)
    {
        var exception = (ValidationException)ex;

        var errors = exception.Errors
            .SelectMany(error => error.Value.Select(message =>
                new ApiError(
                    error.Key,
                    "Validation",
                    message)))
            .ToList();

        await WriteResponse(
            context,
            StatusCodes.Status400BadRequest,
            "Validation failed",
            errors);
    }

    private static async Task HandleNotFoundException(
        HttpContext context,
        Exception ex)
    {
        await WriteResponse(
            context,
            StatusCodes.Status404NotFound,
            "The specified resource was not found.",
            new[]
            {
                new ApiError(
                    string.Empty,
                    "NotFound",
                    ex.Message)
            });
    }

    private static async Task HandleUnauthorizedAccessException(
        HttpContext context,
        Exception ex)
    {
        await WriteResponse(
            context,
            StatusCodes.Status401Unauthorized,
            "Unauthorized");
    }

    private static async Task HandleForbiddenAccessException(
        HttpContext context,
        Exception ex)
    {
        await WriteResponse(
            context,
            StatusCodes.Status403Forbidden,
            "Forbidden");
    }

    private static async Task WriteResponse(
        HttpContext context,
        int statusCode,
        string message,
        IEnumerable<ApiError>? errors = null)
    {
        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsJsonAsync(
            new ApiResponse<object>(
                false,
                message,
                null,
                errors),
            context.RequestAborted);
    }
}
