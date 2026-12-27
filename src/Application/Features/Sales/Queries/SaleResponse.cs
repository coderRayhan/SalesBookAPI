namespace Application.Features.Sales.Queries;

public sealed class SaleResponse
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public List<SaleItemResponse> Items { get; set; }
}
