using Application.Features.Customers.Queries;

namespace Application.Features.Dashboard.Queries;

public sealed record SalesDashboardOverviewResponse(
    decimal TotalSales,
    decimal TotalPaid,
    decimal TotalDue,
    List<CustomerResponse> Customers);
