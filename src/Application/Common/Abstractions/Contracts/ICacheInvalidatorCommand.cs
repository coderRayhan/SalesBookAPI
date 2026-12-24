namespace Application.Common.Abstractions.Contracts;
public interface ICacheInvalidatorCommand : ICommand, IBaseCacheInvalidatorCommand
{
}

public interface ICacheInvalidatorCommand<TResponse> : ICommand<TResponse>, IBaseCacheInvalidatorCommand
{
}

public interface ITenantCacheInvalidatorCommand : ICommand, IBaseCacheInvalidatorCommand
{
}

public interface ITenantCacheInvalidatorCommand<TResponse> : ICommand<TResponse>, IBaseCacheInvalidatorCommand
{
}



public interface IBaseCacheInvalidatorCommand
{
    string[] CacheKeys { get; }
}