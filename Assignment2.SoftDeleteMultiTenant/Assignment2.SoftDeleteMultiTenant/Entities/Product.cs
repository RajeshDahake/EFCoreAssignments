namespace Assignment2.SoftDeleteMultiTenant.Entities;

public class Product : AuditableEntity
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }
}