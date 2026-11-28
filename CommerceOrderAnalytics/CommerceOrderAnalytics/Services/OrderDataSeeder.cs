
using CommerceOrderAnalytics.Data;
using CommerceOrderAnalytics.Models;
using Microsoft.EntityFrameworkCore;

namespace CommerceOrderAnalytics.Services;

public class OrderDataSeeder
{
    private readonly ApplicationDbContext _context;

    public OrderDataSeeder(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> SeedOrdersAsync(int count)
    {
        if (count <= 0)
            throw new ArgumentException(
                "Record count must be greater than zero.");

        if (await _context.Orders.AnyAsync())
            throw new InvalidOperationException(
                "Orders table already contains data.");

        const int batchSize = 1000;

        string[] customers =
        {
            "Rahul Sharma",
            "Amit Patil",
            "Sneha Kulkarni",
            "Priya Deshmukh",
            "Rohit Joshi",
            "Neha More",
            "Akash Pawar",
            "Pooja Shah"
        };

        var random = new Random();

        for (int i = 0; i < count; i += batchSize)
        {
            int currentBatchSize = Math.Min(
                batchSize, count - i);

            var orders = new List<Order>(currentBatchSize);

            for (int j = 0; j < currentBatchSize; j++)
            {
                var orderNumber =
                    $"ORD-{DateTime.UtcNow.Ticks}-{i + j:D6}";

                orders.Add(new Order
                {
                    OrderNumber = orderNumber,
                    CustomerName = customers[
                        random.Next(customers.Length)],
                    TotalAmount = random.Next(100, 50000),
                    Status = (OrderStatus)random.Next(1, 4),
                    OrderDate = DateTime.UtcNow.AddDays(
                        -random.Next(1, 366))
                });
            }

            await _context.Orders.AddRangeAsync(orders);

            await _context.SaveChangesAsync();

            _context.ChangeTracker.Clear();
        }

        return count;
    }
}
