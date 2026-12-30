using System.Text.Json.Serialization;

namespace Application.Features.Customers.Queries;
public sealed class CustomerSaleItemResponse
{
    public Guid Id { get; set; }
    [JsonIgnore]
    public Guid SaleId { get; set; }
    public string ProductName { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
