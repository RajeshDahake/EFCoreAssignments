using ECommerceOrderInventory.DTOs;
using ECommerceOrderInventory.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceOrderInventory.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(
        IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
        CheckoutRequestDto request)
    {
        var result =
            await _orderService.CheckoutAsync(request);

        return Ok(result);
    }
}