namespace Assignment5.HighConcurrencyOrderReservation.Contracts;

public class ReserveOrderRequest
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}