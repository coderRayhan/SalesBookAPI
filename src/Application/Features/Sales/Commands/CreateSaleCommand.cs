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

public sealed record SaleItemRequest(
    string ProductName,
    decimal Quantity,
    string Unit,
    decimal UnitPrice,
    string Remarks
);
public sealed record CreateSaleCommand(
    Guid CustomerId,
    DateTime SaleDate,
    string InvoiceNumber,
    decimal? DiscountAmount,
    decimal? PaidAmount,
    string? Notes,
    string? PaymentMethod,
    List<SaleItemRequest> Items
) : ITenantCacheInvalidatorCommand<Guid>
{
    [JsonIgnore]
    public string[] CacheKeys => [AppCacheKeys.Sales];
}

public sealed class CreateSaleCommandHandler(
    IApplicationDbContext context,
    IUser currentUser
) : ICommandHandler<CreateSaleCommand, Guid>
{
    public async Task<Result<Guid>> Handle(
        CreateSaleCommand request,
        CancellationToken cancellationToken)
    {
        var shopId = currentUser.ShopId;

        var customerExists = await context.Customers
            .AnyAsync(x =>
                x.Id == request.CustomerId &&
                x.ShopId.ToString() == shopId &&
                x.IsActive,
                cancellationToken);

        if (!customerExists)
            return Result.Failure<Guid>(Error.NotFound(nameof(Customer), ErrorMessages.CustomerNotFound));

        if (request.Items.Count == 0)
            return Result.Failure<Guid>(Error.Validation("SaleItem", ErrorMessages.AtleastOneSaleItemRequired));

        if (request.Items.Any(x =>
                string.IsNullOrWhiteSpace(x.ProductName) ||
                x.Quantity <= 0 ||
                x.UnitPrice < 0))
        {
            return Result.Failure<Guid>(Error.Validation("SaleItem", ErrorMessages.InvalidSaleItem));
        }

        var totalAmount = request.Items.Sum(x =>
            decimal.Round(x.Quantity * x.UnitPrice, 2));

        if (request.DiscountAmount < 0 ||
            request.DiscountAmount > totalAmount)
        {
            return Result.Failure<Guid>(Error.Validation("SaleItem", ErrorMessages.InvalidDiscountAmount));
        }

        var sale = new Sale
        {
            CustomerId = request.CustomerId,
            SaleDate = request.SaleDate,
            InvoiceNumber = request.InvoiceNumber,
            TotalAmount = totalAmount,
            DiscountAmount = request.DiscountAmount ?? 0,
            GrandTotal = totalAmount - (request.DiscountAmount ?? 0),
            Notes = request.Notes,
            Items = request.Items.Select(x => new SaleItem
            {
                ProductName = x.ProductName.Trim(),
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                LineTotal = decimal.Round(
                    x.Quantity * x.UnitPrice, 2),
                Unit = x.Unit,
                Remarks = x.Remarks,
            }).ToList()
        };

        context.Sales.Add(sale);

        if(request.PaidAmount is (not null and > 0))
        {
            var paymentData = new CustomerPayment
            {
                Amount = request.PaidAmount ?? 0,
                CustomerId = request.CustomerId,
                IsActive = true,
                PaymentDate = request.SaleDate,
                PaymentMethod = request.PaymentMethod,
                Notes = request.Notes ?? "Paid during sales"
            };

            context.CustomerPayments.Add(paymentData);
        }

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(sale.Id);
    }
}