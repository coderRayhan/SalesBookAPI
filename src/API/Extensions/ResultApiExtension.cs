using Application.Common.Models;
using Domain.Shared;

namespace API.Extensions;

public static class ResultApiExtensions
{
    public static IResult ToApiResult<T>(
        this Result<T> result,
        string successMessage = "Request successful",
        int successStatusCode = StatusCodes.Status200OK)
    {
        if (result.IsSuccess)
        {
            return Results.Json(
                new ApiResponse<T>(
                    true,
                    successMessage,
                    result.Value
                ),
                statusCode: successStatusCode
            );
        }

        return result.ToApiErrorResponse<T>();
    }

    public static IResult ToApiResult(
        this Result result,
        string successMessage = "Request successful",
        int successStatusCode = StatusCodes.Status200OK)
    {
        if (!result.IsSuccess)
            return result.ToApiErrorResponse<object>();

        if (successStatusCode == StatusCodes.Status204NoContent)
            return Results.NoContent();

        return Results.Json(
            new ApiResponse<object>(
                true,
                successMessage,
                null
            ),
            statusCode: successStatusCode
        );
    }
}
