using Application.Common.Abstractions;
using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Features.Identity.AppUsers.Models;
using Domain.Shared;

namespace Application.Features.Identity.AppUsers.Queries;

public sealed record GetAppUserByIdQuery(string Id) 
    : ICacheableQuery<AppUserModel>
{
    public string CacheKey => $"{AppCacheKeys.AppUsers}:{Id}";
    public TimeSpan? Expiration => null;
    public bool? AllowCache => false;
}

internal sealed class GetAppUserByIdQueryHandler(
    IIdentityService identityService)
    : IQueryHandler<GetAppUserByIdQuery, AppUserModel>
{
    public async Task<Result<AppUserModel>> Handle(GetAppUserByIdQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Id) || Guid.Parse(request.Id) == Guid.Empty)
        {
            return new AppUserModel();
        }
        return await identityService.GetUserAsync(request.Id, cancellationToken).ConfigureAwait(false);
    }
}