namespace Assignment5.HighConcurrencyOrderReservation.Services.Interfaces;

public interface IOrderService
{
    Task<int> ReserveAsync(
        int productId,
        int quantity,
        string idempotencyKey,
        CancellationToken cancellationToken);

    Task ConfirmAsync(
        int orderId,
        CancellationToken cancellationToken);

    Task CancelAsync(
        int orderId,
        CancellationToken cancellationToken);
}