namespace Assignment1.InventoryConcurrency.Contracts;

public class InventoryDeductionRequest
{
    public int ProductId { get; set; }

    public int RequestedQuantity { get; set; }
}