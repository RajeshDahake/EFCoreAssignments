using Assignment1.InventoryConcurrency.Persistence;
using Assignment1.InventoryConcurrency.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.InventoryConcurrency.Services;

public class StockReservationService : IStockReservationService
{
    private readonly CommerceDbContext _dbContext;
    private readonly ILogger<StockReservationService> _logger;

    private const int MaxRetryAttempts = 3;

    public StockReservationService(
        CommerceDbContext dbContext,
        ILogger<StockReservationService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<bool> DeductInventoryAsync(
        int productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        var retryAttempt = 0;

        while (retryAttempt < MaxRetryAttempts)
        {
            try
            {
                var inventoryItem =
                    await _dbContext.ProductInventories
                        .SingleOrDefaultAsync(
                            p => p.Id == productId,
                            cancellationToken);

                if (inventoryItem is null)
                {
                    _logger.LogWarning(
                        "Inventory record not found for ProductId {ProductId}",
                        productId);

                    return false;
                }

                if (inventoryItem.QuantityOnHand < quantity)
                {
                    return false;
                }

                inventoryItem.QuantityOnHand -= quantity;

                // Simulate processing time during flash sale.
                // This increases the chance of concurrent updates.
                await Task.Delay(
                    5000,
                    cancellationToken);

                await _dbContext.SaveChangesAsync(
                    cancellationToken);

                return true;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                retryAttempt++;

                if (retryAttempt >= MaxRetryAttempts)
                {
                    _logger.LogError(
                        ex,
                        "Failed to update inventory after retries.");

                    throw;
                }

                foreach (var entry in ex.Entries)
                {
                    var databaseValues =
                        await entry.GetDatabaseValuesAsync(
                            cancellationToken);

                    if (databaseValues is null)
                    {
                        throw;
                    }

                    // Refresh OriginalValues with the latest database values.
                    // This updates RowVersion in Change Tracker while
                    // preserving current changes in memory.
                    entry.OriginalValues.SetValues(
                        databaseValues);
                }

                var delay =
                    TimeSpan.FromMilliseconds(
                        Math.Pow(2, retryAttempt) * 100);

                await Task.Delay(
                    delay,
                    cancellationToken);
            }
        }

        return false;
    }
}