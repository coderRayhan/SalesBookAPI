namespace Application.Features.CustomerPayments.Queries;

public sealed record CustomerPaymentResponse(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    DateTime PaymentDate,
    decimal Amount,
    string? PaymentMethod,
    string? Notes
);