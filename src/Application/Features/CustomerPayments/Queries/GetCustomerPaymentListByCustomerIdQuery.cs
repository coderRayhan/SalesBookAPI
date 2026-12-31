using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Domain.Shared;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.CustomerPayments.Queries;

public sealed record GetCustomerPaymentListByCustomerIdQuery(Guid CustomerId)
    : IQuery<IEnumerable<CustomerPaymentResponse>>;

internal sealed class GetCustomerPaymentListByCustomerIdQueryHandler(
    IApplicationDbContext context,
    IUser user)
    : IQueryHandler<GetCustomerPaymentListByCustomerIdQuery, IEnumerable<CustomerPaymentResponse>>
{
    public async Task<Result<IEnumerable<CustomerPaymentResponse>>> Handle(
        GetCustomerPaymentListByCustomerIdQuery request,
        CancellationToken cancellationToken)
    {
        var data = context.CustomerPayments
            .AsNoTracking()
            .Include(x => x.Customer)
            .Where(x =>
                x.CustomerId == request.CustomerId &&
                x.ShopId.ToString() == user.ShopId).AsEnumerable();

        return Result.Success(data.Adapt<IEnumerable<CustomerPaymentResponse>>());
    }
}
