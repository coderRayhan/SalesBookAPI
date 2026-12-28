namespace Application.Common.Models;

public sealed record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    IEnumerable<ApiError>? Errors = null
);

public sealed record ApiError(
    string Field,
    string Code,
    string Message
);
