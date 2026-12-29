using Domain.Common;

namespace Domain.Entities.Sales;

public class CustomerPayment : AuditableEntityBase
{
    public Guid CustomerId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }
    public virtual Customer Customer { get; set; } = null!;
}
