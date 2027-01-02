using Domain.Common;

namespace Domain.Entities.Sales;

public class SaleItem : AuditableEntityBase
{
    public Guid SaleId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }
    public string Unit { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }
    public string Remarks { get; set; }

    // Navigation property
    public virtual Sale Sale { get; set; } = null!;
}
