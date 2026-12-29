using Application.Common.Abstractions;
using Application.Common.Abstractions.Contracts;
using Application.Common.Abstractions.Identity;
using Domain.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.CustomerPayments.Commands;

public sealed record DeleteCustomerPaymentCommand(
    Guid PaymentId
) : ICommand;

internal sealed class DeleteCustomerPaymentCommandHandler(
    IApplicationDbContext context,
    IUser currentUser)
    : ICommandHandler<DeleteCustomerPaymentCommand>
{
    public async Task<Result> Handle(DeleteCustomerPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await context.CustomerPayments
            .FirstOrDefaultAsync(x =>
                x.Id == request.PaymentId &&
                x.ShopId.ToString() == currentUser.ShopId,
                cancellationToken);

        if (payment is null)
            throw new InvalidOperationException("Payment not found.");

        context.CustomerPayments.Remove(payment);

        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}