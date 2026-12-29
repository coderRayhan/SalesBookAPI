using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Application.Common.Constants;
using Domain.Shared;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.CustomerPayments.Commands;

public sealed record UpdateCustomerPaymentCommand(
    Guid Id,
    Guid CustomerId,
    DateTime PaymentDate,
    decimal Amount,
    string? PaymentMethod,
    string? Notes
) : ICommand;

internal sealed class UpdateCustomerPaymentCommandHandler(
    IApplicationDbContext context,
    IUser currentUser)
    : ICommandHandler<UpdateCustomerPaymentCommand>
{
    public async Task<Result> Handle(UpdateCustomerPaymentCommand request, CancellationToken cancellationToken)
    {
        var shopId = currentUser.ShopId;

        var payment = await context.CustomerPayments
            .FirstOrDefaultAsync(x =>
                x.Id == request.Id &&
                x.ShopId.ToString() == shopId,
                cancellationToken);

        if (payment is null)
            return Result.Failure<Guid>(Error.NotFound(nameof(UpdateCustomerPaymentCommand), ErrorMessages.PaymentNotFound));

        var customerExists = await context.Customers
            .AnyAsync(x =>
                x.Id == request.CustomerId &&
                x.ShopId.ToString() == shopId,
                cancellationToken);

        if (!customerExists)
            return Result.Failure<Guid>(Error.NotFound(nameof(UpdateCustomerPaymentCommand), ErrorMessages.CustomerNotFound));

        if (request.Amount <= 0)
            return Result.Failure<Guid>(Error.Validation(nameof(UpdateCustomerPaymentCommand), ErrorMessages.PaymentMustBeGreaterThanZero));

        request.Adapt(payment);

        // Explicitly assign the validated customer.
        payment.CustomerId = request.CustomerId;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}