using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Constants;
using Domain.Shared;
using Mapster;
using System.Text.Json.Serialization;

namespace Application.Features.Customers.Queries;

public sealed record GetCustomerByIdQuery(Guid? Id)
    : ICacheableQuery<CustomerResponse>
{
    [JsonIgnore]
    public string CacheKey => $"Customer_{Id}";
    [JsonIgnore]
    public TimeSpan? Expiration => null;
    [JsonIgnore]
    public bool? AllowCache => null;
}

internal sealed class GetCustomerByIdQueryHandler(
    IApplicationDbContext context)
    : IQueryHandler<GetCustomerByIdQuery, CustomerResponse>
{
    public async Task<Result<CustomerResponse>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await context.Customers.FindAsync(request.Id, cancellationToken);

        if (entity is null)
            return Result.Failure<CustomerResponse>(Domain.Shared.Error.NotFound(nameof(request), ErrorMessages.EntityNotFound));

        return Result.Success(entity.Adapt<CustomerResponse>());
    }
}