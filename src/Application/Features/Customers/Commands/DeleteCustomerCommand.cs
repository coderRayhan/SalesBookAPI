using Application.Common.Abstractions;
using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Application.Common.Constants;
using Domain.Shared;
using System.Text.Json.Serialization;

namespace Application.Features.Customers.Commands;

public sealed record DeleteCustomerCommand(
    Guid Id)
    : ITenantCacheInvalidatorCommand
{
    [JsonIgnore]
    public string[] CacheKeys => [AppCacheKeys.Customers];
}

internal sealed class DeleteCustomerCommandHandler(
    IApplicationDbContext dbContext)
    : ICommandHandler<DeleteCustomerCommand>
{
    public async Task<Result> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Customers.FindAsync(request.Id, cancellationToken);

        if (entity is null)
            return Result.Failure(Error.NotFound(nameof(entity), ErrorMessages.EntityNotFound));

        dbContext.Customers.Remove(entity);

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
