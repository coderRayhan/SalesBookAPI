namespace Application.Features.Customers.Queries;
public sealed record CustomerSalesHistoryResponse(
    Guid CustomerId,
    string CustomerName,
    List<CustomerSaleResponse> Sales,
    List<CustomerPaymentHistoryResponse> Payments
);
