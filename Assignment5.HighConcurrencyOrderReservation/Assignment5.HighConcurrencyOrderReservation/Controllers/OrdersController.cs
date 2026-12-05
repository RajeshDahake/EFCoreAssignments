using Assignment5.HighConcurrencyOrderReservation.Contracts;
using Assignment5.HighConcurrencyOrderReservation.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Assignment5.HighConcurrencyOrderReservation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(
        IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("reserve")]
    public async Task<IActionResult> Reserve(
    ReserveOrderRequest request,
    [FromHeader(Name = "Idempotency-Key")]
    string idempotencyKey,
    CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return BadRequest(
                "Idempotency-Key header is required.");
        }

        var orderId =
            await _orderService.ReserveAsync(
                request.ProductId,
                request.Quantity,
                idempotencyKey,
                cancellationToken);

        return Ok(new
        {
            OrderId = orderId
        });
    }

    [HttpPost("confirm/{orderId}")]
    public async Task<IActionResult> Confirm(
        int orderId,
        CancellationToken cancellationToken)
    {
        await _orderService
            .ConfirmAsync(
                orderId,
                cancellationToken);

        return Ok(
            "Order confirmed.");
    }

    [HttpPost("cancel/{orderId}")]
    public async Task<IActionResult> Cancel(
        int orderId,
        CancellationToken cancellationToken)
    {
        await _orderService
            .CancelAsync(
                orderId,
                cancellationToken);

        return Ok(
            "Order cancelled.");
    }
}