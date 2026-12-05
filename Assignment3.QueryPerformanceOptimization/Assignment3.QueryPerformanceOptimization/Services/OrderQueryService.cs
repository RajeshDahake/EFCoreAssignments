using Assignment3.QueryPerformanceOptimization.Contracts;
using Assignment3.QueryPerformanceOptimization.Entities;
using Assignment3.QueryPerformanceOptimization.Persistence;
using Assignment3.QueryPerformanceOptimization.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Assignment3.QueryPerformanceOptimization.Services;

public class OrderQueryService : IOrderQueryService
{
    private readonly ApplicationDbContext _dbContext;

    public OrderQueryService(
        ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /*
     * Hot path lookup query.
     * EF Core compiles this query once and reuses it.
     */
    private static readonly Func<
        ApplicationDbContext,
        int,
        Task<Order?>>
        CompiledOrderLookup =
            EF.CompileAsyncQuery(
                (ApplicationDbContext context,
                 int orderId) =>
                    context.Orders
                        .FirstOrDefault(
                            order =>
                                order.Id == orderId));

    public async Task<List<OrderDashboardDto>>
        GetDashboardOrdersAsync()
    {
        return await _dbContext.Orders

            .AsNoTracking()

            .Select(order =>
                new OrderDashboardDto
                {
                    OrderId = order.Id,

                    CustomerName =
                        order.Customer.Name,

                    ItemCount =
                        order.OrderItems.Count(),

                    OrderDate =
                        order.OrderDate
                })

            .ToListAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(
        int orderId)
    {
        return await CompiledOrderLookup(
            _dbContext,
            orderId);
    }

    public async Task<List<Order>>
        GetOrdersWithDetailsAsync()
    {
        return await _dbContext.Orders

            .AsNoTracking()

            .AsSplitQuery()

            .Include(order => order.Customer)

            .Include(order => order.OrderItems)

            .ToListAsync();
    }
}