namespace Assignment1.InventoryConcurrency.Services.Interfaces;

public interface IStockReservationService
{
    Task<bool> DeductInventoryAsync(
        int productId,
        int quantity,
        CancellationToken cancellationToken = default);
}