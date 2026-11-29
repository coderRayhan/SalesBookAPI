using Application.Features.Identity.AppUsers.Commands;
using Application.Features.Identity.Auth.Models;
using Domain.Shared;

namespace Application.Common.Abstractions.Identity;

public interface IMobileAppIdentityService
{
    Task<Result<AuthenticatedResponse>> CreateUserAsync(
        CreateMobileAppUserCommand command,
        CancellationToken cancellationToken = default);

    Task<Result> ChangeDeviceIdAsync(
        string userId,
        string deviceId,
        CancellationToken cancellationToken = default);
}