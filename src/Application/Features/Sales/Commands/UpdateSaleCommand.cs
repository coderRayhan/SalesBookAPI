using Application.Common.Abstractions;
using Application.Common.Abstractions.Caching;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Common.Constants;
using Domain.Entities.Sales;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.Sales.Commands;

public sealed record UpdateSaleCommand(
    Guid Id,
    Guid CustomerId,
    DateTime SaleDate,
    decimal DiscountAmount,
    string? Notes,
    List<SaleItemRequest> Items
) : ITenantCacheInvalidatorCommand
{
    [JsonIgnore]
    public string[] CacheKeys => [AppCacheKeys.Sales];
}

public sealed class UpdateSaleCommandHandler(
    IApplicationDbContext context,
    IUser currentUser
) : ICommandHandler<UpdateSaleCommand>
{
    public async Task<Result> Handle(
        UpdateSaleCommand request,
        CancellationToken cancellationToken)
    {
        var shopId = currentUser.ShopId;

        var sale = await context.Sales
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x =>
                x.Id == request.Id &&
                x.ShopId.ToString() == shopId,
                cancellationToken);

        if (sale is null)
            return Result.Failure<Guid>(Error.NotFound(nameof(Customer), ErrorMessages.EntityNotFound));

        var customerExists = await context.Customers
            .AnyAsync(x =>
                x.Id == request.CustomerId &&
                x.ShopId.ToString() == shopId &&
                x.IsActive,
                cancellationToken);

        if (!customerExists)
            return Result.Failure<Guid>(Error.NotFound(nameof(Customer), ErrorMessages.CustomerNotFound));

        if (request.Items.Count == 0 ||
            request.Items.Any(x =>
                string.IsNullOrWhiteSpace(x.ProductName) ||
                x.Quantity <= 0 ||
                x.UnitPrice < 0))
        {
            return Result.Failure<Guid>(Error.Validation("SaleItem", ErrorMessages.InvalidSaleItem));
        }

        var total = request.Items.Sum(x =>
            decimal.Round(x.Quantity * x.UnitPrice, 2));

        if (request.DiscountAmount < 0 ||
            request.DiscountAmount > total)
            return Result.Failure<Guid>(Error.Validation("SaleItem", ErrorMessages.InvalidDiscountAmount));

        sale.CustomerId = request.CustomerId;
        sale.SaleDate = request.SaleDate;
        sale.TotalAmount = total;
        sale.DiscountAmount = request.DiscountAmount;
        sale.GrandTotal = total - request.DiscountAmount;
        sale.Notes = request.Notes;

        // Replace existing sale items.
        context.SaleItems.RemoveRange(sale.Items);
        sale.Items.Clear();

        foreach (var item in request.Items)
        {
            sale.Items.Add(new SaleItem
            {
                SaleId = sale.Id,
                ProductName = item.ProductName.Trim(),
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = decimal.Round(
                    item.Quantity * item.UnitPrice, 2)
            });
        }

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}