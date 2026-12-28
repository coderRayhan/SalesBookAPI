using Application.Common.Models;

namespace API.Responses;

public class ApiResponses
{
    public static IResult Ok<T>(
        T data,
        string message = "Request successful")
    {
        return Results.Ok(
            new ApiResponse<T>(
                true,
                message,
                data
            )
        );
    }

    public static IResult Created<T>(
        T data,
        string message = "Resource created successfully")
    {
        return Results.Json(
            new ApiResponse<T>(
                true,
                message,
                data
            ),
            statusCode: StatusCodes.Status201Created
        );
    }
}
