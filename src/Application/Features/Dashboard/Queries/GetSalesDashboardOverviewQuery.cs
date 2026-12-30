using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Features.Customers.Queries;
using Dapper;
using Domain.Shared;

namespace Application.Features.Dashboard.Queries;

public sealed record GetSalesDashboardOverviewQuery
    : IQuery<SalesDashboardOverviewResponse>;

internal sealed class GetSalesDashboardOverviewQueryHandler(
    ISqlConnectionFactory sqlConnection,
    IUser user)
    : IQueryHandler<GetSalesDashboardOverviewQuery, SalesDashboardOverviewResponse>
{
    public async Task<Result<SalesDashboardOverviewResponse>> Handle(
        GetSalesDashboardOverviewQuery request,
        CancellationToken cancellationToken)
    {
        var connection = sqlConnection.GetOpenConnection();

        const string sql = """
            SELECT
                COALESCE(SUM(s.GrandTotal), 0) AS TotalSales,
                COALESCE((
                    SELECT SUM(p.Amount)
                    FROM CustomerPayments p
                    WHERE p.ShopId = @ShopId
                ), 0) AS TotalPaid
            FROM Sales s
            WHERE s.ShopId = @ShopId;

            SELECT
                c.Id,
                c.CustomerName,
                c.PhoneNumber,
                COALESCE(s.TotalSales, 0) TotalSales,
                COALESCE(p.PaidAmount, 0) AS PaidAmount,
                COALESCE(s.TotalSales, 0)
                    - COALESCE(p.PaidAmount, 0) AS DueAmount
            FROM Customers c
            LEFT JOIN (
                SELECT
                    ShopId,
                    CustomerId,
                    SUM(GrandTotal) AS TotalSales
                FROM Sales
                WHERE ShopId = @ShopId
                GROUP BY ShopId, CustomerId
            ) s ON s.ShopId = c.ShopId
                AND s.CustomerId = c.Id
            LEFT JOIN (
                SELECT
                    ShopId,
                    CustomerId,
                    SUM(Amount) AS PaidAmount
                FROM CustomerPayments
                WHERE ShopId = @ShopId
                GROUP BY ShopId, CustomerId
            ) p ON p.ShopId = c.ShopId
                AND p.CustomerId = c.Id
            WHERE c.ShopId = @ShopId
            ORDER BY c.CustomerName;
            """;

        using var result = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                new { ShopId = user.ShopId },
                cancellationToken: cancellationToken));

        var summary = await result.ReadSingleAsync<(
            decimal TotalSales,
            decimal TotalPaid)>();

        var customers = (await result
                .ReadAsync<CustomerResponse>())
            .ToList();

        var response = new SalesDashboardOverviewResponse(
            summary.TotalSales,
            summary.TotalPaid,
            summary.TotalSales - summary.TotalPaid,
            customers);

        return Result.Success(response);
    }
}