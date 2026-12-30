namespace Application.Features.Customers.Queries;
public sealed record CustomerPaymentHistoryResponse(
    Guid Id,
    DateTime PaymentDate,
    decimal Amount,
    string? PaymentMethod,
    string? Notes
);
