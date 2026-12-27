using Application.Common.Abstractions;
using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Domain.Entities.Sales;
using Domain.Shared;
using Mapster;
using System.Text.Json.Serialization;

namespace Application.Features.Customers.Commands;

public sealed record CreateCustomerCommand(
    string CustomerName,
    string PhoneNumber,
    string Address)
    : ITenantCacheInvalidatorCommand<Guid>
{
    [JsonIgnore]
    public string[] CacheKeys => [AppCacheKeys.Customers];
}

internal sealed class CreateCustomerCommandHandler(
    IApplicationDbContext dbContext)
    : ICommandHandler<CreateCustomerCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var entity = request.Adapt<Customer>();
        entity.IsActive = true;
        var res = await dbContext.Customers.AddAsync(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }
}
