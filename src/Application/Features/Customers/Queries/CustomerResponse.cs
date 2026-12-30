namespace Application.Features.Customers.Queries;

public record CustomerResponse
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public decimal TotalSales { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal DueAmount { get; set; }
}
