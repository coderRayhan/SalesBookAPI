namespace Domain.Common;

public class AuditableEntityBase : BaseEntity
{
    public DateTime Created { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? LastModified { get; set; }
    public string? LastModifiedBy { get; set; }
    public Guid ShopId { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
}