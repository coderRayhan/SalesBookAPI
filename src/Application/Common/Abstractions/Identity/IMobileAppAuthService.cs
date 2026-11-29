using Application.Features.Identity.Auth.Models;
using Domain.Shared;

namespace Application.Common.Abstractions.Identity;

public interface IMobileAppAuthService
{
    Task<Result<AuthenticatedResponse>> PasswordLessLogin(string username,
        CancellationToken cancellationToken = default);

    Task<Result<AuthenticatedResponse?>> VerifyOtpAsync(string phoneNumber, string code,
        CancellationToken cancellationToken = default);
}