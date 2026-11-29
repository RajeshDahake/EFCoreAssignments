using System.ComponentModel.DataAnnotations;

namespace Assignment1.InventoryConcurrency.Entities;

public class ProductInventory
{
    public int Id { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int QuantityOnHand { get; set; }

    // Used for optimistic concurrency.
    // SQL Server automatically changes this value whenever
    // the row is updated.
    [Timestamp]
    public byte[] RowVersion { get; set; } = default!;
}