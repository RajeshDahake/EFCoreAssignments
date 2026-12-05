namespace Assignment4.DddBulkOperations.Entities;

public class Order
{
    private readonly List<OrderItem> _items = new();

    public int Id { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public bool IsArchived { get; private set; }

    public DateTime? ArchivedAt { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items;

    private Order()
    {
    }

    public Order(DateTime createdAt)
    {
        CreatedAt = createdAt;
    }

    public void AddItem(
        string productName,
        int quantity)
    {
        _items.Add(
            new OrderItem(
                productName,
                quantity));
    }

    public void Archive()
    {
        IsArchived = true;
        ArchivedAt = DateTime.UtcNow;
    }
}