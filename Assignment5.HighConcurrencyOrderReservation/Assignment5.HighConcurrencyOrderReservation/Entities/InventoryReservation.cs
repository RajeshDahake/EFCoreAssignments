namespace Assignment5.HighConcurrencyOrderReservation.Entities;

public class InventoryReservation
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public int OrderId { get; set; }

    public DateTime ReservedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public bool IsReleased { get; set; }
}