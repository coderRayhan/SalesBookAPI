using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Common.DapperQueries;
using Domain.Shared;

namespace Application.Features.CustomerPayments.Queries;

public sealed record GetCustomerPaymentListQuery
    : DataGridModel, IQuery<PaginatedResponse<CustomerPaymentResponse>>
{
    public Guid? CustomerId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

internal sealed class GetCustomerPaymentListQueryHandler(
    ISqlConnectionFactory sqlConnection,
    IUser user)
    : IQueryHandler<GetCustomerPaymentListQuery, PaginatedResponse<CustomerPaymentResponse>>
{
    public async Task<Result<PaginatedResponse<CustomerPaymentResponse>>> Handle(
        GetCustomerPaymentListQuery request,
        CancellationToken cancellationToken)
    {
        var connection = sqlConnection.GetOpenConnection();

        const string sql = """
            SELECT
                P.Id,
                P.CustomerId,
                C.CustomerName,
                P.PaymentDate,
                P.Amount,
                P.PaymentMethod,
                P.Notes
            FROM CustomerPayments P
            INNER JOIN Customers C
                ON P.CustomerId = C.Id
                AND P.ShopId = C.ShopId
            WHERE 1 = 1
                AND P.ShopId = @ShopId
                AND (@CustomerId IS NULL OR P.CustomerId = @CustomerId)
                AND (@FromDate IS NULL OR P.PaymentDate >= @FromDate)
                AND (@ToDate IS NULL OR P.PaymentDate < DATEADD(DAY, 1, @ToDate))
            """;

        var parameters = new
        {
            ShopId = user.ShopId,
            request.CustomerId,
            request.FromDate,
            request.ToDate
        };

        var result = await PaginatedResponse<CustomerPaymentResponse>
            .CreateAsync(connection, sql, request, null, parameters);

        return Result.Success(result);
    }
}