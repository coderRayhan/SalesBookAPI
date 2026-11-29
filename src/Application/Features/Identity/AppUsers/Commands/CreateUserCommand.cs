using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Domain.Shared;
using MediatR;

namespace Application.Features.Identity.AppUsers.Commands;
public sealed record CreateUserCommand(
    string ShopName,
    string UserName,
    string Password,
    string Email,
    string FullName,
    string PhoneNumber,
    string PhotoUrl,
    bool IsActive,
    List<string>? Roles) : ICacheInvalidatorCommand<string>
{
    public string[] CacheKeys => [AppCacheKeys.AppUsers];
}

internal sealed class CreateUserCommandHandler(
    IIdentityService identityService) : ICommandHandler<CreateUserCommand, string>
{
    public async Task<Result<string>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        return await identityService.CreateUserAsync(request, cancellationToken);
    }
}
