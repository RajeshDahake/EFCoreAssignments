using ECommerceOrderInventory.Data;
using ECommerceOrderInventory.DTOs;
using ECommerceOrderInventory.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceOrderInventory.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _dbContext;

    public OrderService(
        ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<string> CheckoutAsync(
        CheckoutRequestDto request)
    {
        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync();

        try
        {
            var product = await _dbContext.Products
                .FirstOrDefaultAsync(x =>
                    x.Id == request.ProductId);

            if (product is null)
            {
                return "Product not found.";
            }

            if (product.StockQuantity < request.Quantity)
            {
                return "Insufficient stock.";
            }

            product.StockQuantity -= request.Quantity;

            var order = new Order
            {
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                CreatedOnUtc = DateTime.UtcNow
            };

            _dbContext.Orders.Add(order);

            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            return "Order placed successfully.";
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();

            return "Product stock changed by another user.";
        }
        catch
        {
            await transaction.RollbackAsync();

            throw;
        }
    }
}