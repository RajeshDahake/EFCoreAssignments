namespace Assignment5.HighConcurrencyOrderReservation.Entities;

public class Order
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    // Used to prevent duplicate orders when the client retries.
    public string IdempotencyKey { get; set; }
        = string.Empty;

    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public Product Product { get; set; } = null!;
}