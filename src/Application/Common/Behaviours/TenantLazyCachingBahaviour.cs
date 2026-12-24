using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Application.Common.Behaviours;

internal sealed class TenantLazyCachingBahaviour<TRequest, TResponse>(
    IDistributedCacheService cacheService,
    IUser user,
    ILogger<TenantLazyCachingBahaviour<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ITenantCacheableQuery
    where TResponse : Result
{
    private static readonly JsonSerializerOptions serializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        IncludeFields = true
    };
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var cacheKeyArr = request.CacheKey.Split(':', 2);

        if (cacheKeyArr.Length != 2)
            throw new InvalidOperationException("Invalid tenant cache key format.");

        var cacheKey = $"{cacheKeyArr[0]}:{user.ShopId}:{cacheKeyArr[1]}";

        if (request.AllowCache ?? true)
        {
            string? cachedJson = await cacheService.GetStringAsync(cacheKey, cancellationToken);
            if (cachedJson is not null)
            {
                logger.LogInformation("Cache(Tenant) hit for {RequestName} with key {CacheKey}",
                    typeof(TRequest).Name, cacheKey);

                return JsonSerializer.Deserialize<TResponse>(cachedJson, serializerOptions)!;
            }
        }

        TResponse result = await next();

        if (result.IsSuccess)
        {
            string json = JsonSerializer.Serialize(result, serializerOptions);

            await cacheService.SetStringAsync(
                cacheKey,
                json,
                request.Expiration,
                cancellationToken).ConfigureAwait(false);

            logger.LogInformation("Added to cache: {RequestName} with key {CacheKey}",
                typeof(TRequest).Name,
                cacheKey);
        }

        return result;
    }
}
