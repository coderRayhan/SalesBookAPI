using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Common.DapperQueries;
using Domain.Shared;

namespace Application.Features.Customers.Queries;

public sealed record GetCustomerListQuery(
    IUser user)
    : DataGridModel, ICacheableQuery<PaginatedResponse<CustomerResponse>>
{
    public string CacheKey => $"Customers:{user.ShopId}_{PageNumber}_{PageSize}";
}

internal sealed class GetCustomerListQueryHandler(
    ISqlConnectionFactory sqlConnection,
    IUser user)
    : IQueryHandler<GetCustomerListQuery, PaginatedResponse<CustomerResponse>>
{
    public async Task<Result<PaginatedResponse<CustomerResponse>>> Handle(GetCustomerListQuery request, CancellationToken cancellationToken)
    {
        var connection = sqlConnection.GetOpenConnection();

        var sql = """
        SELECT *
        FROM dbo.Customers AS C
        WHERE C.ShopId = @ShopId
        """;

        var parameters = new
        {
            ShopId = user.ShopId
        };

        var result = await PaginatedResponse<CustomerResponse>
            .CreateAsync(connection, sql, request, null, parameters);

        return Result.Success(result);
    }
}