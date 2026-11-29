using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Domain.Shared;

namespace Application.Features.Identity.AppUsers.Commands;
public sealed record UpdateUserCommand(
    string Id,
    string UserName,
    string Email,
    string FullName,
    string PhoneNumber,
    string PhotoUrl,
    bool IsActive,
    List<string>? Roles)
: ICacheInvalidatorCommand
{
    public string[] CacheKeys => [AppCacheKeys.AppUsers];
}

internal sealed class UpdateUserCommandHandler(
    IIdentityService identityService)
: ICommandHandler<UpdateUserCommand>
{
    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        return await identityService.UpdateUserAsync(request, cancellationToken);
    }
}
