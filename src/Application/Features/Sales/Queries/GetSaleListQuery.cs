using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Common.DapperQueries;
using Domain.Shared;

namespace Application.Features.Sales.Queries;

public sealed record GetSaleListQuery
    : DataGridModel, ITenantCacheableQuery<PaginatedResponse<SalesListResponse>>
{
    public Guid? CustomerId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string CacheKey => $"Sales:{PageNumber}_{PageSize}";
}

internal sealed class GetSaleListQueryHandler(
    ISqlConnectionFactory sqlConnection,
    IUser user)
    : IQueryHandler<GetSaleListQuery, PaginatedResponse<SalesListResponse>>
{
    public async Task<Result<PaginatedResponse<SalesListResponse>>> Handle(GetSaleListQuery request, CancellationToken cancellationToken)
    {
        var connection = sqlConnection.GetOpenConnection();

        var sql = """
        SELECT
        	S.Id,
        	S.InvoiceNumber,
        	S.SaleDate,
        	S.TotalAmount,
        	S.DiscountAmount,
        	S.GrandTotal,
        	S.CustomerId,
        	C.CustomerName
        FROM Sales S
        INNER JOIN Customers C ON S.CustomerId = C.Id AND S.ShopId = C.ShopId
        WHERE 1 = 1
        AND S.ShopId = @ShopId
        AND (@CustomerId IS NULL OR s.CustomerId = @CustomerId)
        AND (@FromDate IS NULL OR s.SaleDate >= @FromDate)
        AND (@ToDate IS NULL OR s.SaleDate < DATEADD(DAY, 1, @ToDate))
        """;

        var parameters = new
        {
            ShopId = user.ShopId,
            CustomerId = request.CustomerId,
            FromDate = request.FromDate,
            ToDate = request.ToDate
        };

        var result = await PaginatedResponse<SalesListResponse>
            .CreateAsync(connection, sql, request, null, parameters);

        return Result.Success(result);
    }
}
