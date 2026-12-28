using API.Responses;
using Application.Common.Models;
using Domain.Shared;
using Microsoft.AspNetCore.Mvc;

namespace API.Extensions;

public static class ResultExtensions
{
    public static IResult ToApiResponse<T>(
        this Result<T> result,
        string successMessage = "Request successful")
    {
        if (result.IsSuccess)
        {
            return Results.Ok(
                new ApiResponse<T>(
                    true,
                    successMessage,
                    result.Value
                ));
        }

        return result.ToApiErrorResponse<T>();
    }

    public static IResult ToApiErrorResponse<T>(
        this Result result)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException();

        var statusCode = GetStatusCode(result.Error.ErrorType);

        return Results.Json(
            new ApiResponse<T>(
                false,
                result.Error.Message,
                default,
                new[]
                {
                    new ApiError(
                        string.Empty,
                        result.Error.Code,
                        result.Error.Message
                    )
                }
            ),
            statusCode: statusCode
        );
    }
    public static IResult ToProblemDetails(this Result result)
    {
        if (result.IsSuccess) throw new InvalidOperationException();

        return Results.Problem(
            statusCode: GetStatusCode(result.Error.ErrorType),
            title: GetTitle(result.Error.ErrorType),
            type: GetType(result.Error.ErrorType),
            detail: result.Error.Message,
            extensions: new Dictionary<string, object?>
            {
                {"errors", result.Error }
            });
    }
    
    public static RouteHandlerBuilder WithProblemResponses(this RouteHandlerBuilder builder) =>
        builder
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
            .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
    public static RouteHandlerBuilder WithProblemApiResponses<T>(this RouteHandlerBuilder builder) =>
        builder
            .Produces<ApiResponse<T>>(StatusCodes.Status400BadRequest)
            .Produces<ApiResponse<T>>(StatusCodes.Status401Unauthorized)
            .Produces<ApiResponse<T>>(StatusCodes.Status403Forbidden)
            .Produces<ApiResponse<T>>(StatusCodes.Status404NotFound)
            .Produces<ApiResponse<T>>(StatusCodes.Status409Conflict)
            .Produces<ApiResponse<T>>(StatusCodes.Status500InternalServerError);

    private static int GetStatusCode(ErrorType errorType) =>
        errorType switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError

        };

    private static string GetTitle(ErrorType errorType) =>
        errorType switch
        {
            ErrorType.Validation => "Bad Request",
            ErrorType.Unauthorized => "Unauthorized",
            ErrorType.Forbidden => "Forbidden",
            ErrorType.NotFound => "Not Found",
            ErrorType.Conflict => "Conflict",
            _ => "Internal Server Error"
        };

    private static string GetType(ErrorType errorType) =>
        errorType switch
        {
            ErrorType.Validation => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            ErrorType.Unauthorized => "https://tools.ietf.org/html/rfc7235#section-3.1",
            ErrorType.Forbidden => "https://tools.ietf.org/html/rfc7231#section-6.5.3",
            ErrorType.NotFound => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
            ErrorType.Conflict => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
            _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1"
        };
}
