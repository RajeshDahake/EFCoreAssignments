using Assignment5.HighConcurrencyOrderReservation.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Assignment5.HighConcurrencyOrderReservation.BackgroundServices;

public class ReservationCleanupService
    : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ReservationCleanupService(
        IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope =
                _scopeFactory.CreateScope();

            var dbContext =
                scope.ServiceProvider
                     .GetRequiredService<ApplicationDbContext>();

            var expiredReservations =
                await dbContext.InventoryReservations
                    .Where(x =>
                        !x.IsReleased &&
                        x.ExpiresAt < DateTime.UtcNow)
                    .ToListAsync(stoppingToken);

            foreach (var reservation in expiredReservations)
            {
                reservation.IsReleased = true;
            }

            await dbContext.SaveChangesAsync(
                stoppingToken);

            await Task.Delay(
                TimeSpan.FromMinutes(1),
                stoppingToken);
        }
    }
}