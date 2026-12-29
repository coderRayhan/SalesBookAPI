using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Common.Constants;
using Domain.Shared;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.CustomerPayments.Queries;

public sealed record GetCustomerPaymentByIdQuery(Guid Id)
    : IQuery<CustomerPaymentResponse>;

internal sealed class GetCustomerPaymentByIdQueryHandler(
    IApplicationDbContext context,
    IUser user)
    : IQueryHandler<GetCustomerPaymentByIdQuery, CustomerPaymentResponse>
{
    public async Task<Result<CustomerPaymentResponse>> Handle(
        GetCustomerPaymentByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await context.CustomerPayments
            .AsNoTracking()
            .Include(x => x.Customer)
            .FirstOrDefaultAsync(x =>
                x.Id == request.Id &&
                x.ShopId.ToString() == user.ShopId,
                cancellationToken);

        if (entity is null)
            return Result.Failure<CustomerPaymentResponse>(
                Error.NotFound(
                    nameof(request),
                    ErrorMessages.EntityNotFound));

        return Result.Success(entity.Adapt<CustomerPaymentResponse>());
    }
}