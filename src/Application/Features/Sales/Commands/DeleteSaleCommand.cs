using Application.Common.Abstractions;
using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Common.Constants;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.Sales.Commands;

public sealed record DeleteSaleCommand(
    Guid SaleId
) : ITenantCacheInvalidatorCommand
{
    [JsonIgnore]
    public string[] CacheKeys => [AppCacheKeys.Sales];
}

public sealed class DeleteSaleCommandHandler(
    IApplicationDbContext context,
    IUser currentUser
) : ICommandHandler<DeleteSaleCommand>
{
    public async Task<Result> Handle(
        DeleteSaleCommand request,
        CancellationToken cancellationToken)
    {
        var shopId = currentUser.ShopId;

        var sale = await context.Sales
            .FirstOrDefaultAsync(x =>
                x.Id == request.SaleId &&
                x.ShopId.ToString() == shopId,
                cancellationToken);

        if (sale is null)
            return Result.Failure(Error.NotFound(nameof(DeleteSaleCommand), ErrorMessages.EntityNotFound));

        context.Sales.Remove(sale);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}