using Assignment5.HighConcurrencyOrderReservation.Entities;
using Assignment5.HighConcurrencyOrderReservation.Persistence;
using Assignment5.HighConcurrencyOrderReservation.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Assignment5.HighConcurrencyOrderReservation.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _dbContext;

    public OrderService(
        ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> ReserveAsync(
        int productId,
        int quantity,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var existingOrder =
            await _dbContext.Orders
                .FirstOrDefaultAsync(
                    x => x.IdempotencyKey == idempotencyKey,
                    cancellationToken);

        if (existingOrder is not null)
        {
            return existingOrder.Id;
        }

        var product =
            await _dbContext.Products
                .FirstOrDefaultAsync(
                    x => x.Id == productId,
                    cancellationToken);

        if (product is null)
        {
            throw new InvalidOperationException(
                "Product not found.");
        }

        if (product.AvailableQuantity < quantity)
        {
            throw new InvalidOperationException(
                "Insufficient inventory.");
        }

        product.AvailableQuantity -= quantity;

        var order = new Order
        {
            ProductId = productId,
            Quantity = quantity,
            Status = OrderStatus.Reserved,
            CreatedAt = DateTime.UtcNow,
            IdempotencyKey = idempotencyKey
        };

        _dbContext.Orders.Add(order);

        await _dbContext.SaveChangesAsync(
            cancellationToken);

        var reservation =
            new InventoryReservation
            {
                ProductId = productId,
                OrderId = order.Id,
                Quantity = quantity,
                ReservedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
            };

        _dbContext.InventoryReservations
            .Add(reservation);

        await _dbContext.SaveChangesAsync(
            cancellationToken);

        return order.Id;
    }

    public async Task ConfirmAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        var order =
            await _dbContext.Orders
                .FirstOrDefaultAsync(
                    x => x.Id == orderId,
                    cancellationToken);

        if (order is null)
        {
            throw new InvalidOperationException(
                "Order not found.");
        }

        order.Status = OrderStatus.Confirmed;

        await _dbContext.SaveChangesAsync(
            cancellationToken);
    }

    public async Task CancelAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        var order =
            await _dbContext.Orders
                .FirstOrDefaultAsync(
                    x => x.Id == orderId,
                    cancellationToken);

        if (order is null)
        {
            throw new InvalidOperationException(
                "Order not found.");
        }

        if (order.Status != OrderStatus.Reserved)
        {
            return;
        }

        var product =
            await _dbContext.Products
                .FirstAsync(
                    x => x.Id == order.ProductId,
                    cancellationToken);

        product.AvailableQuantity += order.Quantity;

        order.Status = OrderStatus.Cancelled;

        await _dbContext.SaveChangesAsync(
            cancellationToken);
    }
}