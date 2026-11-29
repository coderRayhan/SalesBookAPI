using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Features.Identity.Auth.Models;
using Domain.Shared;

namespace Application.Features.Identity.AppUsers.Commands;

public sealed record CreateMobileAppUserCommand(
    string ShopName,
    string FullName,
    string PhoneNumber,
    string DeviceId
) : ICacheInvalidatorCommand<AuthenticatedResponse>
{
    public string[] CacheKeys => [AppCacheKeys.AppUsers];
}

internal sealed class CreateMobileAppUserCommandHandler(
    IMobileAppIdentityService identityService)
    : ICommandHandler<CreateMobileAppUserCommand, AuthenticatedResponse>
{
    public async Task<Result<AuthenticatedResponse>> Handle(CreateMobileAppUserCommand request,
        CancellationToken cancellationToken)
    {
        return await identityService.CreateUserAsync(request, cancellationToken);
    }
}