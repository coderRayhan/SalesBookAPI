using Domain.Common;

namespace Domain.Entities.Sales;

public class Sale : AuditableEntityBase
{

    public Guid CustomerId { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime SaleDate { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public string? Notes { get; set; }

    // Navigation properties
    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<SaleItem> Items { get; set; }
        = new List<SaleItem>();
}
