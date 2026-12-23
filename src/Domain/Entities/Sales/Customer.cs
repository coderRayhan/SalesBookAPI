using Domain.Common;

namespace Domain.Entities.Sales;

public class Customer : AuditableEntityBase
{
    public string CustomerName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}
