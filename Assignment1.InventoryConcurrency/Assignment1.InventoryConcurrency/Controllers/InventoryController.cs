using Assignment1.InventoryConcurrency.Contracts;
using Assignment1.InventoryConcurrency.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Assignment1.InventoryConcurrency.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IStockReservationService _stockReservationService;

    public InventoryController(
        IStockReservationService stockReservationService)
    {
        _stockReservationService = stockReservationService;
    }

    [HttpPost("deduct-stock")]
    public async Task<IActionResult> DeductStock(
        InventoryDeductionRequest request,
        CancellationToken cancellationToken)
    {
        var result =
            await _stockReservationService
                .DeductInventoryAsync(
                    request.ProductId,
                    request.RequestedQuantity,
                    cancellationToken);

        if (!result)
        {
            return BadRequest(
                "Insufficient inventory available.");
        }

        return Ok(
            "Inventory deducted successfully.");
    }
}