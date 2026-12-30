using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Dapper;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Customers.Queries;

public sealed record GetCustomerDropdownQuery : IQuery<IEnumerable<CustomerDropdownResponse>>;

internal sealed class GetCustomerDropdownQueryHandler(
    ISqlConnectionFactory sqlConnection,
    IUser user)
    : IQueryHandler<GetCustomerDropdownQuery, IEnumerable<CustomerDropdownResponse>>
{
    public async Task<Result<IEnumerable<CustomerDropdownResponse>>> Handle(GetCustomerDropdownQuery request, CancellationToken cancellationToken)
    {
        var connection = sqlConnection.GetOpenConnection();
        var sql = $"""
            SELECT
                Id,
                CustomerName,
                PhoneNumber
            FROM Customers
            WHERE ShopId = @ShopId
            AND IsActive = 1
            """;
        var result = await connection.QueryAsync<CustomerDropdownResponse>(
            new CommandDefinition(
                sql,
                new
                {
                    ShopId = user.ShopId
                },
                cancellationToken: cancellationToken));

        return Result.Success(result);
    }
}

