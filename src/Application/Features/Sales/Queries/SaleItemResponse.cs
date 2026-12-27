namespace Application.Features.Sales.Queries;

public sealed class SaleItemResponse
{
    public Guid Id { get; set; }
    public string ProductName { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
