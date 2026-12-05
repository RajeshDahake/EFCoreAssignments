namespace Assignment4.DddBulkOperations.Entities;

public class OrderItem
{
    public int Id { get; private set; }

    public string ProductName { get; private set; }
        = string.Empty;

    public int Quantity { get; private set; }

    private OrderItem()
    {
    }

    public OrderItem(
        string productName,
        int quantity)
    {
        ProductName = productName;
        Quantity = quantity;
    }
}