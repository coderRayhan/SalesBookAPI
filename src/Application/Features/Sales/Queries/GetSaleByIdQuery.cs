using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Dapper;
using Domain.Shared;

namespace Application.Features.Sales.Queries;

public sealed record GetSaleByIdQuery(
    Guid Id)
    : IQuery<SaleResponse>;

internal sealed class GetSaleByIdQueryHandler(
    ISqlConnectionFactory sqlConnection,
    IUser currentUser)
    : IQueryHandler<GetSaleByIdQuery, SaleResponse>
{
    public async Task<Result<SaleResponse>> Handle(GetSaleByIdQuery request, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                s.Id,
                s.InvoiceNumber,
                s.CustomerId,
                c.CustomerName,
                s.SaleDate,
                s.TotalAmount,
                s.DiscountAmount,
                s.GrandTotal,
                s.Notes
            FROM dbo.Sales s
            INNER JOIN dbo.Customers c
                ON c.Id = s.CustomerId
                AND c.ShopId = s.ShopId
            WHERE s.Id = @Id
                AND s.ShopId = @ShopId;

            SELECT
                si.Id,
                si.ProductName,
                si.Quantity,
                si.UnitPrice,
                si.LineTotal
            FROM dbo.SaleItems si
            INNER JOIN dbo.Sales s
                ON s.Id = si.SaleId
            WHERE s.Id = @Id
                AND s.ShopId = @ShopId;
            """;

        var connection = sqlConnection.GetOpenConnection();
        using var result = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                new
                {
                    request.Id,
                    ShopId = currentUser.ShopId
                },
                cancellationToken: cancellationToken));

        var sale = await result.ReadSingleOrDefaultAsync<SaleResponse>();

        if (sale is null)
            return null;

        sale.Items = (await result.ReadAsync<SaleItemResponse>())
            .ToList();

        return Result.Success(sale);
    }
}
