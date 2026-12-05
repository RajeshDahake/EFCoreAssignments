namespace Assignment4.DddBulkOperations.Services.Interfaces;

public interface IOrderService
{
    Task<int> ArchiveOldOrdersAsync(
        DateTime archiveBeforeDate);
}