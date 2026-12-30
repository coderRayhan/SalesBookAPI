namespace Application.Features.Customers.Queries;
public sealed class CustomerSaleResponse
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public string? Notes { get; set; }

    public List<CustomerSaleItemResponse> Items { get; set; } = [];
}
