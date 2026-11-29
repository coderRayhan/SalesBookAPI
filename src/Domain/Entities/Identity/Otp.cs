using Domain.Common;

namespace Domain.Entities.Identity;

public class Otp : AuditableEntityBase
{
    public string Phone { get; set; } = "";
    public string CodeHash { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public int Attempts { get; set; }
    public DateTime? ConsumedAt { get; set; }
}