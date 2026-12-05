using Assignment3.QueryPerformanceOptimization.Contracts;
using Assignment3.QueryPerformanceOptimization.Entities;

namespace Assignment3.QueryPerformanceOptimization.Services.Interfaces;

public interface IOrderQueryService
{
    Task<List<OrderDashboardDto>>
        GetDashboardOrdersAsync();

    Task<Order?> GetOrderByIdAsync(
        int orderId);

    Task<List<Order>>
        GetOrdersWithDetailsAsync();
}