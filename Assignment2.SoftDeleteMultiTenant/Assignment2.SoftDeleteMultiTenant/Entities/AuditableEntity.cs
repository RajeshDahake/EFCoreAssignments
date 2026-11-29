namespace Assignment2.SoftDeleteMultiTenant.Entities;

public abstract class AuditableEntity
{
    public int TenantId { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }
}