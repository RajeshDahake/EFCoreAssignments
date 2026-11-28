namespace ProductCatalogSystem.Models;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string Category { get; set; } = string.Empty;

    public bool IsDeleted { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; }
        = new HashSet<OrderItem>();
}