using Assignment4.DddBulkOperations.Persistence;
using Assignment4.DddBulkOperations.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Assignment4.DddBulkOperations.Services;

public class OrderService
    : IOrderService
{
    private readonly ApplicationDbContext _dbContext;

    public OrderService(
        ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> ArchiveOldOrdersAsync(
        DateTime archiveBeforeDate)
    {
        return await _dbContext.Orders

            .Where(order =>
                !order.IsArchived &&
                order.CreatedAt < archiveBeforeDate)

            .ExecuteUpdateAsync(setters =>
                setters
                    .SetProperty(
                        order => order.IsArchived,
                        true)

                    .SetProperty(
                        order => order.ArchivedAt,
                        DateTime.UtcNow));
    }
}