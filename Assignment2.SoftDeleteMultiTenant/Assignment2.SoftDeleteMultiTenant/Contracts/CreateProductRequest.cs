namespace Assignment2.SoftDeleteMultiTenant.Contracts;

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }
}