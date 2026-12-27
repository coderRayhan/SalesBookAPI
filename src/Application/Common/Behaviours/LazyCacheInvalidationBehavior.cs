using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Common.Behaviours;

internal sealed class LazyCacheInvalidationBehavior<TRequest, TResponse>(
    ILazyCacheService cacheService,
    IUser user,
    ILogger<LazyCacheInvalidationBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBaseCacheInvalidatorCommand
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var type = typeof(TRequest);
        var restype = typeof(TResponse);
        var response = await next().ConfigureAwait(false);

        // Skip invalidation if the command failed.
        if (response is Result result && !result.IsSuccess)
            return response;

        if (request.CacheKeys is not { Length: > 0 })
            return response;

        var isTenantCommand =
            request is ITenantCacheInvalidatorCommand ||
            request is ITenantCacheInvalidatorCommand<TResponse>;

        var cacheKeys = request.CacheKeys
            .Select(key => isTenantCommand
                ? $"{key}:{user.ShopId}"
                : key)
            .Distinct()
            .ToArray();

        var tasks = cacheKeys.Select(async cacheKey =>
        {
            await cacheService.RemoveByPrefixAsync(
                cacheKey,
                cancellationToken);

            logger.LogInformation(
                "Cache invalidated for key pattern: {CacheKey} by {RequestName}",
                cacheKey,
                typeof(TRequest).Name);
        });

        await Task.WhenAll(tasks);

        return response;
    }
}
