using Assignment3.QueryPerformanceOptimization.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Assignment3.QueryPerformanceOptimization.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderQueryService _orderQueryService;

    public OrdersController(
        IOrderQueryService orderQueryService)
    {
        _orderQueryService = orderQueryService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var result =
            await _orderQueryService
                .GetDashboardOrdersAsync();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(
        int id)
    {
        var result =
            await _orderQueryService
                .GetOrderByIdAsync(id);

        return Ok(result);
    }

    [HttpGet("details")]
    public async Task<IActionResult> Details()
    {
        var result =
            await _orderQueryService
                .GetOrdersWithDetailsAsync();

        return Ok(result);
    }
}