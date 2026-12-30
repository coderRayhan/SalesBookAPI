using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Common.Constants;
using Dapper;
using Domain.Shared;

namespace Application.Features.Customers.Queries;
public sealed record GetCustomerSalesHistoryQuery(Guid CustomerId)
    : IQuery<CustomerSalesHistoryResponse>;

internal sealed class GetCustomerSalesHistoryQueryHandler(
    ISqlConnectionFactory sqlConnection,
    IUser user)
    : IQueryHandler<GetCustomerSalesHistoryQuery, CustomerSalesHistoryResponse>
{
    public async Task<Result<CustomerSalesHistoryResponse>> Handle(
        GetCustomerSalesHistoryQuery request,
        CancellationToken cancellationToken)
    {
        const string sql = """
            -- 1. Customer information
            SELECT
                c.Id,
                c.CustomerName
            FROM dbo.Customers c
            WHERE c.Id = @CustomerId
                AND c.ShopId = @ShopId;

            -- 2. Customer sales
            SELECT
                s.Id,
                s.InvoiceNumber,
                s.SaleDate,
                s.TotalAmount,
                s.DiscountAmount,
                s.GrandTotal,
                s.Notes
            FROM dbo.Sales s
            WHERE s.CustomerId = @CustomerId
                AND s.ShopId = @ShopId
                --AND s.Status = 'Posted'
            ORDER BY s.SaleDate DESC, s.Id DESC;

            -- 3. Sale items
            SELECT
                si.Id,
                si.SaleId,
                si.ProductName,
                si.Quantity,
                si.UnitPrice,
                si.LineTotal
            FROM dbo.SaleItems si
            INNER JOIN dbo.Sales s
                ON s.Id = si.SaleId
            WHERE s.CustomerId = @CustomerId
                AND s.ShopId = @ShopId
                --AND s.Status = 'Posted'
            ORDER BY s.SaleDate DESC, si.Id;

            -- 4. Customer payments
            SELECT
                p.Id,
                p.PaymentDate,
                p.Amount,
                p.PaymentMethod,
                p.Notes
            FROM dbo.CustomerPayments p
            WHERE p.CustomerId = @CustomerId
                AND p.ShopId = @ShopId
            ORDER BY p.PaymentDate DESC, p.Id DESC;
            """;

        var connection = sqlConnection.GetOpenConnection();

        using var result = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                new
                {
                    request.CustomerId,
                    ShopId = user.ShopId
                },
                cancellationToken: cancellationToken));

        //// Customer
        var customer = await result.ReadSingleOrDefaultAsync<CustomerResponse>();

        if (customer is null)
        {
            return Result.Failure<CustomerSalesHistoryResponse>(
                Error.NotFound(
                    nameof(request.CustomerId),
                    ErrorMessages.EntityNotFound));
        }

        // Sales
        var sales = (await result.ReadAsync<CustomerSaleResponse>())
            .ToList();

        // Sale items
        var saleItems = (await result.ReadAsync<CustomerSaleItemResponse>())
            .ToList();

        // Payments
        var payments = (await result.ReadAsync<CustomerPaymentHistoryResponse>())
            .ToList();

        // Attach items to their respective sales
        var itemsLookup = saleItems.ToLookup(x => x.SaleId);

        foreach (var sale in sales)
        {
            sale.Items = itemsLookup[sale.Id].ToList();
        }

        var response = new CustomerSalesHistoryResponse(
            customer.Id,
            customer.CustomerName,
            sales,
            payments);

        return Result.Success(response);
    }
}