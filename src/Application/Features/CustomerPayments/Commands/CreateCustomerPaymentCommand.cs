using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Common.Constants;
using Domain.Entities.Sales;
using Domain.Shared;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.CustomerPayments.Commands;

public sealed record CreateCustomerPaymentCommand(
    Guid CustomerId,
    DateTime PaymentDate,
    decimal Amount,
    string? PaymentMethod,
    string? Notes
) : ICommand<Guid>;

internal sealed class CreateCustomerPaymentCommandHandler(
    IApplicationDbContext context,
    IUser currentUser)
    : ICommandHandler<CreateCustomerPaymentCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateCustomerPaymentCommand request, CancellationToken cancellationToken)
    {
        var shopId = currentUser.ShopId;

        var customerExists = await context.Customers
            .AnyAsync(x =>
                x.Id == request.CustomerId &&
                x.ShopId.ToString() == shopId,
                cancellationToken);

        if (!customerExists)
            return Result.Failure<Guid>(Error.NotFound(nameof(CreateCustomerPaymentCommand), ErrorMessages.CustomerNotFound));

        if (request.Amount <= 0)
            return Result.Failure<Guid>(Error.Validation(nameof(CreateCustomerPaymentCommand), ErrorMessages.PaymentMustBeGreaterThanZero));

        var payment = request.Adapt<CustomerPayment>();

        context.CustomerPayments.Add(payment);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(payment.Id);
    }
}