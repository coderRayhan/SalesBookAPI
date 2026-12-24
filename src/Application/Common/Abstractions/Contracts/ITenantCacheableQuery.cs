using System.Text.Json.Serialization;

namespace Application.Common.Abstractions.Contracts
{
    public interface ITenantCacheableQuery
    {
        [JsonIgnore]
        string CacheKey { get; }
        TimeSpan? Expiration { get; }
        bool? AllowCache { get; }
    }

    public interface ITenantCacheableQuery<TResponse> : ITenantCacheableQuery, IQuery<TResponse>;
}
