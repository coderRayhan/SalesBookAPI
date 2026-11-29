using Domain.Common;

namespace Domain.Entities.Identity;

public class Shop : AuditableEntityBase
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Address { get; set; }
}